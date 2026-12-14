using AcadexMvc.Data;
using AcadexMvc.Models;
using AcadexMvc.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AcadexMvc.Controllers;

public class DepartmentsController : Controller
{
    private readonly AcadexDbContext _db;
    private readonly ILogger<DepartmentsController> _logger;

    public DepartmentsController(AcadexDbContext db, ILogger<DepartmentsController> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<IActionResult> Index(string? category, string? q)
    {
        List<Department> allDepartments;
        bool usingDb = false;

        try
        {
            var dbDepartments = await _db.Departments
                .AsNoTracking()
                .Include(d => d.Tracks.OrderBy(t => t.DisplayOrder))
                .OrderBy(d => d.DisplayOrder)
                .ToListAsync();

            if (dbDepartments.Count > 0)
            {
                allDepartments = dbDepartments;
                usingDb = true;
            }
            else
            {
                allDepartments = DepartmentRoadmapSeed.GetDefaultDepartments();
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not load Departments from ACADEXDb; using fallback.");
            allDepartments = DepartmentRoadmapSeed.GetDefaultDepartments();
        }

        var categories = allDepartments.Select(d => d.Category).Distinct().ToList();

        IEnumerable<Department> filtered = allDepartments;
        if (!string.IsNullOrWhiteSpace(category))
        {
            filtered = filtered.Where(d => d.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            filtered = filtered.Where(d =>
                d.Code.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                d.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                d.Summary.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                d.CareerDirections.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                d.Tracks.Any(t =>
                    t.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    t.LearnTopics.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    t.ToolsAndPlatforms.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    t.Projects.Contains(term, StringComparison.OrdinalIgnoreCase)));
        }

        return View(new DepartmentsIndexViewModel
        {
            Departments = filtered.ToList(),
            Categories = categories,
            SelectedCategory = category,
            SearchQuery = q,
            UsingDatabase = usingDb
        });
    }

    public async Task<IActionResult> Details(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return RedirectToAction(nameof(Index));
        }

        Department? dept = null;
        try
        {
            dept = await _db.Departments
                .AsNoTracking()
                .Include(d => d.Tracks.OrderBy(t => t.DisplayOrder))
                .FirstOrDefaultAsync(d =>
                    d.Slug == id.ToLower() ||
                    d.Code == id.ToUpper() ||
                    d.Id.ToString() == id);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not load Department {DepartmentId} from ACADEXDb; using fallback.", id);
        }

        dept ??= DepartmentRoadmapSeed.GetDefaultDepartments()
            .FirstOrDefault(d =>
                d.Slug.Equals(id, StringComparison.OrdinalIgnoreCase) ||
                d.Code.Equals(id, StringComparison.OrdinalIgnoreCase) ||
                d.Id.ToString() == id);

        if (dept == null)
        {
            return NotFound();
        }

        return View(dept);
    }
}
