using AcadexMvc.Data;
using AcadexMvc.Models;
using AcadexMvc.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AcadexMvc.Controllers;

public class InternshipsController : Controller
{
    public const int FreeCvDropLimit = 2;
    public const decimal SubscriptionPriceUsd = 10.00m;
    private const string GraduateEmailCookie = "Acadex_GraduateEmail";
    private static readonly string[] AllowedCvExtensions = [".pdf", ".doc", ".docx"];
    private const long MaxCvBytes = 5 * 1024 * 1024;

    private readonly AcadexDbContext _db;
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<InternshipsController> _logger;

    public InternshipsController(AcadexDbContext db, IWebHostEnvironment env, ILogger<InternshipsController> logger)
    {
        _db = db;
        _env = env;
        _logger = logger;
    }

    public async Task<IActionResult> Index(string? dept, string? roleType, string? q, string? email)
    {
        var activeEmail = ResolveGraduateEmail(email);
        List<InternshipVacancy> allVacancies;
        List<Company> companies;
        int dropsUsed = 0;
        bool hasSub = false;
        bool usingDb = false;

        try
        {
            var dbVacancies = await _db.InternshipVacancies
                .AsNoTracking()
                .Include(v => v.Company)
                .Include(v => v.Applications)
                .Where(v => v.IsActive)
                .OrderByDescending(v => v.CreatedAt)
                .ToListAsync();

            var dbCompanies = await _db.Companies
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync();

            if (dbVacancies.Count > 0 || dbCompanies.Count > 0)
            {
                allVacancies = dbVacancies;
                companies = dbCompanies;
                usingDb = true;

                if (!string.IsNullOrWhiteSpace(activeEmail))
                {
                    (dropsUsed, hasSub) = await GetGraduateQuotaAsync(activeEmail);
                }
            }
            else
            {
                allVacancies = InternshipSeed.GetDefaultVacancies();
                companies = InternshipSeed.GetDefaultCompanies();
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not query InternshipVacancies from ACADEXDb; using fallback.");
            allVacancies = InternshipSeed.GetDefaultVacancies();
            companies = InternshipSeed.GetDefaultCompanies();
        }

        IEnumerable<InternshipVacancy> filtered = allVacancies;
        if (!string.IsNullOrWhiteSpace(dept))
        {
            filtered = filtered.Where(v => v.DepartmentCode.Equals(dept.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(roleType))
        {
            filtered = filtered.Where(v => v.RoleType.Equals(roleType.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            filtered = filtered.Where(v =>
                v.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                v.RequiredSkills.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                v.Location.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                v.Description.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                (v.Company?.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        return View(new InternshipsIndexViewModel
        {
            Vacancies = filtered.ToList(),
            Companies = companies,
            SelectedDepartment = dept,
            SelectedRoleType = roleType,
            SearchQuery = q,
            GraduateEmail = activeEmail,
            CvDropsUsed = dropsUsed,
            FreeDropsLimit = FreeCvDropLimit,
            HasActiveSubscription = hasSub,
            UsingDatabase = usingDb
        });
    }

    public async Task<IActionResult> Details(int id, string? email)
    {
        var activeEmail = ResolveGraduateEmail(email);
        var vm = await BuildVacancyDetailsViewModelAsync(id, activeEmail);
        if (vm == null)
        {
            return NotFound();
        }

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DropCv(DropCvInput input)
    {
        var normalizedEmail = input.GraduateEmail?.Trim().ToLowerInvariant() ?? string.Empty;
        if (!string.IsNullOrWhiteSpace(normalizedEmail))
        {
            SaveGraduateEmailCookie(normalizedEmail);
        }

        if (!ModelState.IsValid)
        {
            var invalidVm = await BuildVacancyDetailsViewModelAsync(input.VacancyId, normalizedEmail, input);
            return invalidVm == null ? NotFound() : View("Details", invalidVm);
        }

        try
        {
            var vacancy = await _db.InternshipVacancies
                .Include(v => v.Company)
                .FirstOrDefaultAsync(v => v.Id == input.VacancyId && v.IsActive);

            if (vacancy == null)
            {
                return NotFound();
            }

            var (usedDrops, hasSub) = await GetGraduateQuotaAsync(normalizedEmail);

            var alreadyApplied = await _db.InternshipApplications
                .AnyAsync(a => a.VacancyId == input.VacancyId && a.GraduateEmail == normalizedEmail);

            if (alreadyApplied)
            {
                TempData["ErrorMessage"] = $"You already dropped your CV for \"{vacancy.Title}\" using {normalizedEmail}.";
                return RedirectToAction(nameof(Details), new { id = input.VacancyId, email = normalizedEmail });
            }

            // Enforce 2 free CV drops limit unless the graduate has a $10 subscription
            if (!hasSub && usedDrops >= FreeCvDropLimit)
            {
                TempData["ErrorMessage"] =
                    $"You have used all {FreeCvDropLimit} free CV drops ({usedDrops}/{FreeCvDropLimit}). Purchase the $10 subscription to drop more CVs.";
                return RedirectToAction(nameof(Subscribe), new { email = normalizedEmail, returnVacancyId = input.VacancyId });
            }

            if (input.CvFile == null || input.CvFile.Length == 0)
            {
                ModelState.AddModelError("Input.CvFile", "Please attach your CV file (.pdf, .doc, or .docx).");
                var missingFileVm = await BuildVacancyDetailsViewModelAsync(input.VacancyId, normalizedEmail, input);
                return missingFileVm == null ? NotFound() : View("Details", missingFileVm);
            }

            var ext = Path.GetExtension(input.CvFile.FileName).ToLowerInvariant();
            if (!AllowedCvExtensions.Contains(ext))
            {
                ModelState.AddModelError("Input.CvFile", "Only PDF, DOC, or DOCX CV files are accepted.");
                var badExtVm = await BuildVacancyDetailsViewModelAsync(input.VacancyId, normalizedEmail, input);
                return badExtVm == null ? NotFound() : View("Details", badExtVm);
            }

            if (input.CvFile.Length > MaxCvBytes)
            {
                ModelState.AddModelError("Input.CvFile", "CV file must be 5 MB or smaller.");
                var largeFileVm = await BuildVacancyDetailsViewModelAsync(input.VacancyId, normalizedEmail, input);
                return largeFileVm == null ? NotFound() : View("Details", largeFileVm);
            }

            var webRoot = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
            var uploadsDir = Path.Combine(webRoot, "uploads", "cvs");
            Directory.CreateDirectory(uploadsDir);

            var storedFileName = $"{Guid.NewGuid():N}{ext}";
            var physicalPath = Path.Combine(uploadsDir, storedFileName);
            await using (var stream = new FileStream(physicalPath, FileMode.Create))
            {
                await input.CvFile.CopyToAsync(stream);
            }

            var appRecord = new InternshipApplication
            {
                VacancyId = input.VacancyId,
                GraduateName = input.GraduateName.Trim(),
                GraduateEmail = normalizedEmail,
                DepartmentCode = input.DepartmentCode.Trim().ToUpperInvariant(),
                CvFileName = Path.GetFileName(input.CvFile.FileName),
                CvStoredPath = $"/uploads/cvs/{storedFileName}",
                PortfolioUrl = string.IsNullOrWhiteSpace(input.PortfolioUrl) ? null : input.PortfolioUrl.Trim(),
                CoverNote = string.IsNullOrWhiteSpace(input.CoverNote) ? null : input.CoverNote.Trim(),
                SubmittedAt = DateTime.UtcNow
            };

            _db.InternshipApplications.Add(appRecord);
            await _db.SaveChangesAsync();

            var newCount = usedDrops + 1;
            var quotaSummary = hasSub
                ? "Unlimited CV Drops active."
                : $"{Math.Max(0, FreeCvDropLimit - newCount)} of {FreeCvDropLimit} free CV drops remaining.";

            TempData["StatusMessage"] = $"CV dropped for \"{vacancy.Title}\" at {vacancy.Company?.Name}! {quotaSummary}";
            return RedirectToAction(nameof(Details), new { id = input.VacancyId, email = normalizedEmail });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not submit CV drop to ACADEXDb.");
            TempData["ErrorMessage"] = "Database unavailable. Run Database/ACADEX_Hosted.sql (or ACADEX.sql) first.";
            return RedirectToAction(nameof(Details), new { id = input.VacancyId });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Subscribe(string? email, int? returnVacancyId)
    {
        var activeEmail = ResolveGraduateEmail(email);
        int dropsUsed = 0;
        bool alreadySubscribed = false;

        if (!string.IsNullOrWhiteSpace(activeEmail))
        {
            try
            {
                (dropsUsed, alreadySubscribed) = await GetGraduateQuotaAsync(activeEmail);
            }
            catch
            {
                // Fallback to 0 when database is unreachable
            }
        }

        return View(new SubscribeViewModel
        {
            GraduateEmail = activeEmail ?? string.Empty,
            ReturnVacancyId = returnVacancyId,
            CvDropsUsed = dropsUsed,
            AlreadySubscribed = alreadySubscribed,
            SubscriptionPriceUsd = SubscriptionPriceUsd
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Subscribe(SubscribeViewModel input)
    {
        var normalizedEmail = input.GraduateEmail?.Trim().ToLowerInvariant() ?? string.Empty;
        if (!ModelState.IsValid)
        {
            return View(input);
        }

        try
        {
            var existing = await _db.GraduateSubscriptions
                .FirstOrDefaultAsync(s => s.GraduateEmail == normalizedEmail);

            if (existing != null)
            {
                existing.IsActive = true;
                existing.AmountUsd = SubscriptionPriceUsd;
                existing.PaymentMethod = input.PaymentMethod;
                existing.PaymentReference = $"ACX-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";
                existing.PurchasedAt = DateTime.UtcNow;
            }
            else
            {
                _db.GraduateSubscriptions.Add(new GraduateSubscription
                {
                    GraduateEmail = normalizedEmail,
                    GraduateName = input.GraduateName.Trim(),
                    PlanName = "Unlimited CV Drops",
                    AmountUsd = SubscriptionPriceUsd,
                    PaymentMethod = input.PaymentMethod,
                    PaymentReference = $"ACX-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}",
                    IsActive = true,
                    PurchasedAt = DateTime.UtcNow
                });
            }

            await _db.SaveChangesAsync();
            SaveGraduateEmailCookie(normalizedEmail);

            TempData["StatusMessage"] = $"$10 subscription activated for {normalizedEmail}! You can now drop unlimited CVs.";

            if (input.ReturnVacancyId.HasValue)
            {
                return RedirectToAction(nameof(Details), new { id = input.ReturnVacancyId.Value, email = normalizedEmail });
            }

            return RedirectToAction(nameof(Index), new { email = normalizedEmail });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not activate $10 subscription in ACADEXDb.");
            ModelState.AddModelError(string.Empty, "Database unavailable. Run Database/ACADEX_Hosted.sql (or ACADEX.sql) first.");
            return View(input);
        }
    }

    [HttpGet]
    public async Task<IActionResult> PostVacancy()
    {
        return View(await LoadPostVacancyViewModelAsync(new PostVacancyViewModel
        {
            Vacancy = new InternshipVacancy { Deadline = DateTime.UtcNow.AddDays(30) }
        }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PostVacancy(PostVacancyViewModel input)
    {
        ModelState.Remove("Vacancy.Company");

        bool addingNewCompany = !input.SelectedCompanyId.HasValue || input.SelectedCompanyId.Value <= 0;
        if (addingNewCompany)
        {
            if (string.IsNullOrWhiteSpace(input.NewCompanyName))
                ModelState.AddModelError(nameof(input.NewCompanyName), "Select an existing company or enter a new company name.");
            if (string.IsNullOrWhiteSpace(input.NewCompanySector))
                ModelState.AddModelError(nameof(input.NewCompanySector), "Please enter the company's industry sector.");
            if (string.IsNullOrWhiteSpace(input.NewCompanyLocation))
                ModelState.AddModelError(nameof(input.NewCompanyLocation), "Please enter the company location.");
            if (string.IsNullOrWhiteSpace(input.NewCompanyEmail))
                ModelState.AddModelError(nameof(input.NewCompanyEmail), "Please enter the industry authority contact email.");
        }

        if (!ModelState.IsValid)
        {
            return View(await LoadPostVacancyViewModelAsync(input));
        }

        try
        {
            int companyId;
            string companyName;

            if (addingNewCompany)
            {
                var company = new Company
                {
                    Name = input.NewCompanyName!.Trim(),
                    IndustrySector = input.NewCompanySector!.Trim(),
                    Location = input.NewCompanyLocation!.Trim(),
                    ContactEmail = input.NewCompanyEmail!.Trim(),
                    WebsiteUrl = string.IsNullOrWhiteSpace(input.NewCompanyWebsite) ? null : input.NewCompanyWebsite.Trim(),
                    IsVerifiedAuthority = true,
                    CreatedAt = DateTime.UtcNow
                };
                _db.Companies.Add(company);
                await _db.SaveChangesAsync();
                companyId = company.Id;
                companyName = company.Name;
            }
            else
            {
                var existingCompany = await _db.Companies.FindAsync(input.SelectedCompanyId!.Value);
                if (existingCompany == null)
                {
                    ModelState.AddModelError(nameof(input.SelectedCompanyId), "Selected company was not found.");
                    return View(await LoadPostVacancyViewModelAsync(input));
                }

                companyId = existingCompany.Id;
                companyName = existingCompany.Name;
            }

            var vacancy = new InternshipVacancy
            {
                CompanyId = companyId,
                Title = input.Vacancy.Title.Trim(),
                DepartmentCode = input.Vacancy.DepartmentCode.Trim().ToUpperInvariant(),
                RoleType = input.Vacancy.RoleType.Trim(),
                WorkMode = input.Vacancy.WorkMode.Trim(),
                Location = input.Vacancy.Location.Trim(),
                StipendOrSalary = string.IsNullOrWhiteSpace(input.Vacancy.StipendOrSalary) ? "Paid Internship" : input.Vacancy.StipendOrSalary.Trim(),
                RequiredSkills = input.Vacancy.RequiredSkills.Trim(),
                Description = input.Vacancy.Description.Trim(),
                Deadline = input.Vacancy.Deadline,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _db.InternshipVacancies.Add(vacancy);
            await _db.SaveChangesAsync();

            TempData["StatusMessage"] = $"Vacancy \"{vacancy.Title}\" posted under {companyName}!";
            return RedirectToAction(nameof(PostVacancy));
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not save vacancy to ACADEXDb.");
            ModelState.AddModelError(string.Empty, "Database unavailable. Run Database/ACADEX_Hosted.sql (or ACADEX.sql) first.");
            return View(await LoadPostVacancyViewModelAsync(input));
        }
    }

    public async Task<IActionResult> Applicants(int id)
    {
        try
        {
            var vacancy = await _db.InternshipVacancies
                .AsNoTracking()
                .Include(v => v.Company)
                .Include(v => v.Applications.OrderByDescending(a => a.SubmittedAt))
                .FirstOrDefaultAsync(v => v.Id == id);

            if (vacancy != null)
            {
                return View(vacancy);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not load applicants for vacancy {VacancyId}.", id);
        }

        var fallback = InternshipSeed.GetDefaultVacancies().FirstOrDefault(v => v.Id == id);
        return fallback == null ? NotFound() : View(fallback);
    }

    private async Task<VacancyDetailsViewModel?> BuildVacancyDetailsViewModelAsync(int id, string? email, DropCvInput? existingInput = null)
    {
        InternshipVacancy? vacancy = null;
        bool usingDb = false;
        int dropsUsed = 0;
        bool hasSub = false;
        bool alreadyApplied = false;

        try
        {
            vacancy = await _db.InternshipVacancies
                .AsNoTracking()
                .Include(v => v.Company)
                .Include(v => v.Applications)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (vacancy != null)
            {
                usingDb = true;
                if (!string.IsNullOrWhiteSpace(email))
                {
                    (dropsUsed, hasSub) = await GetGraduateQuotaAsync(email);
                    alreadyApplied = vacancy.Applications.Any(a => a.GraduateEmail.Equals(email, StringComparison.OrdinalIgnoreCase));
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not query vacancy {VacancyId} from ACADEXDb; using fallback.", id);
        }

        vacancy ??= InternshipSeed.GetDefaultVacancies().FirstOrDefault(v => v.Id == id);
        if (vacancy == null)
        {
            return null;
        }

        var input = existingInput ?? new DropCvInput
        {
            VacancyId = vacancy.Id,
            GraduateEmail = email ?? string.Empty,
            DepartmentCode = vacancy.DepartmentCode
        };

        return new VacancyDetailsViewModel
        {
            Vacancy = vacancy,
            Input = input,
            CvDropsUsed = dropsUsed,
            FreeDropsLimit = FreeCvDropLimit,
            HasActiveSubscription = hasSub,
            AlreadyAppliedToThisVacancy = alreadyApplied,
            UsingDatabase = usingDb
        };
    }

    private async Task<PostVacancyViewModel> LoadPostVacancyViewModelAsync(PostVacancyViewModel vm)
    {
        try
        {
            var companies = await _db.Companies.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
            var recent = await _db.InternshipVacancies
                .AsNoTracking()
                .Include(v => v.Company)
                .Include(v => v.Applications)
                .OrderByDescending(v => v.CreatedAt)
                .Take(12)
                .ToListAsync();

            vm.ExistingCompanies = companies.Select(c => new SelectListItem($"{c.Name} ({c.IndustrySector})", c.Id.ToString())).ToList();
            vm.RecentVacancies = recent;
            vm.UsingDatabase = true;
        }
        catch
        {
            var fallbackCompanies = InternshipSeed.GetDefaultCompanies();
            vm.ExistingCompanies = fallbackCompanies.Select(c => new SelectListItem($"{c.Name} ({c.IndustrySector})", c.Id.ToString())).ToList();
            vm.RecentVacancies = InternshipSeed.GetDefaultVacancies();
            vm.UsingDatabase = false;
        }

        return vm;
    }

    private async Task<(int UsedDrops, bool HasActiveSubscription)> GetGraduateQuotaAsync(string normalizedEmail)
    {
        var used = await _db.InternshipApplications
            .CountAsync(a => a.GraduateEmail == normalizedEmail);

        var hasSub = await _db.GraduateSubscriptions
            .AnyAsync(s => s.GraduateEmail == normalizedEmail && s.IsActive);

        return (used, hasSub);
    }

    private string? ResolveGraduateEmail(string? queryEmail)
    {
        if (!string.IsNullOrWhiteSpace(queryEmail))
        {
            var cleaned = queryEmail.Trim().ToLowerInvariant();
            SaveGraduateEmailCookie(cleaned);
            return cleaned;
        }

        if (Request.Cookies.TryGetValue(GraduateEmailCookie, out var cookieVal) && !string.IsNullOrWhiteSpace(cookieVal))
        {
            return cookieVal.Trim().ToLowerInvariant();
        }

        return null;
    }

    private void SaveGraduateEmailCookie(string normalizedEmail)
    {
        Response.Cookies.Append(GraduateEmailCookie, normalizedEmail, new CookieOptions
        {
            HttpOnly = true,
            IsEssential = true,
            Expires = DateTimeOffset.UtcNow.AddDays(30)
        });
    }
}
