using AcadexMvc.Data;
using AcadexMvc.Models;
using AcadexMvc.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AcadexMvc.Controllers;

public class CoursesController : Controller
{
    private readonly AcadexDbContext _db;
    private readonly ILogger<CoursesController> _logger;

    public CoursesController(AcadexDbContext db, ILogger<CoursesController> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<IActionResult> Index(string? part, string? q)
    {
        List<CseCourse> allCourses;
        bool usingDb = false;

        try
        {
            var dbCourses = await _db.CseCourses
                .AsNoTracking()
                .Include(c => c.CareerPath)
                .OrderBy(c => c.CourseNumber)
                .ToListAsync();

            if (dbCourses.Count > 0)
            {
                allCourses = dbCourses;
                usingDb = true;
            }
            else
            {
                allCourses = AcadexPreviewFallback.GetDefaultCourses();
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not load CseCourses from ACADEXDb; using fallback.");
            allCourses = AcadexPreviewFallback.GetDefaultCourses();
        }

        var parts = allCourses.Select(c => c.PartName).Distinct().ToList();

        IEnumerable<CseCourse> filtered = allCourses;
        if (!string.IsNullOrWhiteSpace(part))
        {
            filtered = filtered.Where(c => c.PartName.Equals(part, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            filtered = filtered.Where(c =>
                c.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                c.AcademyTopics.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                c.OutsideAcademySkills.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                c.ToolsAndPlatforms.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                c.PracticalProjects.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        return View(new CoursesIndexViewModel
        {
            Courses = filtered.ToList(),
            Parts = parts,
            SelectedPart = part,
            SearchQuery = q,
            UsingDatabase = usingDb
        });
    }

    public async Task<IActionResult> Details(int id)
    {
        CseCourse? course = null;
        try
        {
            course = await _db.CseCourses
                .AsNoTracking()
                .Include(c => c.CareerPath)
                .FirstOrDefaultAsync(c => c.Id == id || c.CourseNumber == id);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not load CseCourse {CourseId} from ACADEXDb; checking fallback.", id);
        }

        course ??= AcadexPreviewFallback.GetDefaultCourses()
            .FirstOrDefault(c => c.Id == id || c.CourseNumber == id);

        if (course == null)
        {
            return NotFound();
        }

        return View(course);
    }
}
