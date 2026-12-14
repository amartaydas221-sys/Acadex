using AcadexMvc.Data;
using AcadexMvc.Models;
using AcadexMvc.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AcadexMvc.Controllers;

public class RoadmapController : Controller
{
    private readonly AcadexDbContext _db;
    private readonly ILogger<RoadmapController> _logger;

    public RoadmapController(AcadexDbContext db, ILogger<RoadmapController> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<IActionResult> Index(int? studentId)
    {
        try
        {
            var student = await _db.Students
                .AsNoTracking()
                .Include(s => s.CareerPath)
                .Include(s => s.RoadmapMilestones.OrderBy(m => m.StepOrder))
                .FirstOrDefaultAsync(s => !studentId.HasValue || s.Id == studentId.Value);

            if (student != null)
            {
                ViewBag.UsingDatabase = true;
                return View(student);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not load roadmap from AcadexDb; using fallback preview.");
        }

        var fallback = AcadexPreviewFallback.GetDefaultLandingViewModel();
        fallback.FeaturedStudent.RoadmapMilestones = fallback.Milestones;
        ViewBag.UsingDatabase = false;
        return View(fallback.FeaturedStudent);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateProgress(int milestoneId, int progressPercent)
    {
        try
        {
            var milestone = await _db.RoadmapMilestones.FindAsync(milestoneId);
            if (milestone != null)
            {
                milestone.ProgressPercent = Math.Clamp(progressPercent, 0, 100);
                milestone.IsCompleted = milestone.ProgressPercent == 100;
                await _db.SaveChangesAsync();

                var studentMilestones = await _db.RoadmapMilestones
                    .Where(m => m.StudentId == milestone.StudentId)
                    .ToListAsync();

                var student = await _db.Students.FindAsync(milestone.StudentId);
                if (student != null && studentMilestones.Count > 0)
                {
                    student.WeeklyProgressPercent = (int)Math.Round(studentMilestones.Average(m => m.ProgressPercent));
                    await _db.SaveChangesAsync();
                }

                TempData["StatusMessage"] = $"Updated \"{milestone.Title}\" to {milestone.ProgressPercent}%.";
                return RedirectToAction(nameof(Index), new { studentId = milestone.StudentId });
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to update milestone progress in AcadexDb.");
            TempData["ErrorMessage"] = "Database unavailable. Run Database/ACADEX.sql in SQL Server Management Studio first.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Build(int? careerPathId)
    {
        var vm = await LoadBuildViewModelAsync(new RoadmapRequest
        {
            TargetCareerPathId = careerPathId ?? 1
        });
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Build(BuildRoadmapViewModel input)
    {
        if (!ModelState.IsValid)
        {
            var invalidVm = await LoadBuildViewModelAsync(input.Request);
            return View(invalidVm);
        }

        try
        {
            input.Request.CreatedAt = DateTime.UtcNow;
            _db.RoadmapRequests.Add(input.Request);
            await _db.SaveChangesAsync();

            TempData["StatusMessage"] = $"Your personalized roadmap request for {input.Request.StudentName} was saved to SQL Server!";
            return RedirectToAction(nameof(Build));
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not save RoadmapRequest to AcadexDb.");
            ModelState.AddModelError(string.Empty, "Could not connect to SQL Server (ACADEXDb). Please execute Database/ACADEX.sql in SSMS and verify your connection string in appsettings.json.");
            var errorVm = await LoadBuildViewModelAsync(input.Request);
            return View(errorVm);
        }
    }

    private async Task<BuildRoadmapViewModel> LoadBuildViewModelAsync(RoadmapRequest request)
    {
        try
        {
            var paths = await _db.CareerPaths.AsNoTracking().Where(c => c.IsActive).OrderBy(c => c.Id).ToListAsync();
            var recent = await _db.RoadmapRequests
                .AsNoTracking()
                .Include(r => r.TargetCareerPath)
                .OrderByDescending(r => r.CreatedAt)
                .Take(5)
                .ToListAsync();

            return new BuildRoadmapViewModel
            {
                Request = request,
                CareerPathOptions = paths.Select(p => new SelectListItem(p.Title, p.Id.ToString())).ToList(),
                RecentRequests = recent,
                UsingDatabase = true
            };
        }
        catch
        {
            var fallbackPaths = AcadexPreviewFallback.GetDefaultCareerPaths();
            return new BuildRoadmapViewModel
            {
                Request = request,
                CareerPathOptions = fallbackPaths.Select(p => new SelectListItem(p.Title, p.Id.ToString())).ToList(),
                RecentRequests = new List<RoadmapRequest>(),
                UsingDatabase = false
            };
        }
    }
}
