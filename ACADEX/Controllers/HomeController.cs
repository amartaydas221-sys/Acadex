using System.Diagnostics;
using AcadexMvc.Data;
using AcadexMvc.Models;
using AcadexMvc.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AcadexMvc.Controllers;

public class HomeController : Controller
{
    private readonly AcadexDbContext _db;
    private readonly ILogger<HomeController> _logger;

    public HomeController(AcadexDbContext db, ILogger<HomeController> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<IActionResult> Index(int? studentId)
    {
        try
        {
            var students = await _db.Students
                .AsNoTracking()
                .Include(s => s.CareerPath)
                .OrderBy(s => s.Id)
                .ToListAsync();

            if (students.Count > 0)
            {
                var featured = studentId.HasValue
                    ? students.FirstOrDefault(s => s.Id == studentId.Value) ?? students[0]
                    : students[0];

                var milestones = await _db.RoadmapMilestones
                    .AsNoTracking()
                    .Where(m => m.StudentId == featured.Id)
                    .OrderBy(m => m.StepOrder)
                    .ToListAsync();

                var skills = await _db.SkillBreakdowns
                    .AsNoTracking()
                    .Where(sk => sk.StudentId == featured.Id)
                    .OrderBy(sk => sk.DisplayOrder)
                    .ToListAsync();

                var vm = new LandingPageViewModel
                {
                    FeaturedStudent = featured,
                    SocialProofStudents = students.Take(3).ToList(),
                    Milestones = milestones,
                    Skills = skills,
                    CareerMatchTitle = featured.CareerPath?.Title ?? "Software Engineering / Full-Stack",
                    TotalStudentsCount = 2000 + students.Count,
                    UsingDatabase = true
                };

                return View(vm);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not query ACADEXDb; rendering preview fallback data.");
        }

        return View(AcadexPreviewFallback.GetDefaultLandingViewModel());
    }

    public async Task<IActionResult> Features(string? dept)
    {
        List<EssentialSkill> skills;
        List<LearningResource> allResources;
        bool usingDb = false;

        try
        {
            skills = await _db.EssentialSkills.AsNoTracking().OrderBy(s => s.DisplayOrder).ToListAsync();
            allResources = await _db.LearningResources.AsNoTracking().OrderBy(r => r.DisplayOrder).ToListAsync();
            if (skills.Count > 0 || allResources.Count > 0)
            {
                usingDb = true;
            }
            else
            {
                skills = AcadexPreviewFallback.GetDefaultEssentialSkills();
                allResources = AcadexPreviewFallback.GetDefaultResources();
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not query EssentialSkills/LearningResources from ACADEXDb; using fallback.");
            skills = AcadexPreviewFallback.GetDefaultEssentialSkills();
            allResources = AcadexPreviewFallback.GetDefaultResources();
        }

        var deptFilters = allResources
            .Select(r => r.Category.Contains("·") ? r.Category.Split('·')[0].Trim() : r.Category)
            .Distinct()
            .ToList();

        var filteredResources = string.IsNullOrWhiteSpace(dept)
            ? allResources
            : allResources.Where(r => r.Category.StartsWith(dept.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();

        return View(new FeaturesViewModel
        {
            EssentialSkills = skills,
            Resources = filteredResources,
            DepartmentFilters = deptFilters,
            SelectedDepartment = dept,
            UsingDatabase = usingDb
        });
    }

    public async Task<IActionResult> HowItWorks()
    {
        try
        {
            var semesters = await _db.SemesterPlans.AsNoTracking().OrderBy(s => s.SemesterNumber).ToListAsync();
            if (semesters.Count > 0)
            {
                return View(new HowItWorksViewModel
                {
                    Semesters = semesters,
                    UsingDatabase = true
                });
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not query SemesterPlans from ACADEXDb; using fallback.");
        }

        return View(new HowItWorksViewModel
        {
            Semesters = AcadexPreviewFallback.GetDefaultSemesters(),
            UsingDatabase = false
        });
    }

    public async Task<IActionResult> CareerPaths()
    {
        try
        {
            var paths = await _db.CareerPaths
                .AsNoTracking()
                .Where(c => c.IsActive)
                .OrderByDescending(c => c.MatchBaselinePercent)
                .ToListAsync();

            if (paths.Count > 0)
            {
                ViewBag.UsingDatabase = true;
                return View(paths);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not query CareerPaths from ACADEXDb; using fallback.");
        }

        ViewBag.UsingDatabase = false;
        return View(AcadexPreviewFallback.GetDefaultCareerPaths());
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
