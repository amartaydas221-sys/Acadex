using AcadexMvc.Data;
using AcadexMvc.Models;
using AcadexMvc.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AcadexMvc.Controllers;

public class ChecklistController : Controller
{
    private readonly AcadexDbContext _db;
    private readonly ILogger<ChecklistController> _logger;

    public ChecklistController(AcadexDbContext db, ILogger<ChecklistController> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<IActionResult> Index(int? studentId, string? dept)
    {
        var selectedCode = NormalizeDeptCode(dept);
        Student student;
        List<ChecklistItem> allItems;
        bool usingDb = false;

        try
        {
            var dbStudent = await _db.Students
                .AsNoTracking()
                .FirstOrDefaultAsync(s => !studentId.HasValue || s.Id == studentId.Value);

            if (dbStudent != null)
            {
                var dbItems = await _db.ChecklistItems
                    .AsNoTracking()
                    .Where(ci => ci.StudentId == dbStudent.Id)
                    .OrderBy(ci => ci.DisplayOrder)
                    .ToListAsync();

                if (dbItems.Count > 0)
                {
                    student = dbStudent;
                    allItems = dbItems;
                    usingDb = true;
                }
                else
                {
                    student = dbStudent;
                    allItems = DepartmentChecklistSeed.GetAllDefaultChecklistItems();
                }
            }
            else
            {
                student = AcadexPreviewFallback.GetDefaultStudent();
                allItems = DepartmentChecklistSeed.GetAllDefaultChecklistItems();
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not query ChecklistItems from ACADEXDb; using fallback.");
            student = AcadexPreviewFallback.GetDefaultStudent();
            allItems = DepartmentChecklistSeed.GetAllDefaultChecklistItems();
        }

        var summaries = DepartmentChecklistSeed.DepartmentCatalog
            .Select(d =>
            {
                var deptItems = allItems.Where(i => i.DepartmentCode.Equals(d.Code, StringComparison.OrdinalIgnoreCase)).ToList();
                return new DepartmentChecklistSummary
                {
                    Code = d.Code,
                    Name = d.Name,
                    TotalCount = deptItems.Count,
                    CompletedCount = deptItems.Count(i => i.IsCompleted)
                };
            })
            .ToList();

        var selectedItems = allItems
            .Where(i => i.DepartmentCode.Equals(selectedCode, StringComparison.OrdinalIgnoreCase))
            .OrderBy(i => i.DisplayOrder)
            .ToList();

        var selectedDeptName = DepartmentChecklistSeed.DepartmentCatalog
            .FirstOrDefault(d => d.Code.Equals(selectedCode, StringComparison.OrdinalIgnoreCase)).Name
            ?? "Computer Science and Engineering";

        return View(new ChecklistViewModel
        {
            Student = student,
            SelectedDepartmentCode = selectedCode,
            SelectedDepartmentName = selectedDeptName,
            Departments = summaries,
            Items = selectedItems,
            UsingDatabase = usingDb
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int itemId, string? dept)
    {
        var selectedCode = NormalizeDeptCode(dept);
        try
        {
            var item = await _db.ChecklistItems.FindAsync(itemId);
            if (item != null)
            {
                item.IsCompleted = !item.IsCompleted;
                await _db.SaveChangesAsync();
                TempData["StatusMessage"] = $"[{item.DepartmentCode}] Marked \"{item.Title}\" as {(item.IsCompleted ? "completed" : "pending")}.";
                return RedirectToAction(nameof(Index), new { studentId = item.StudentId, dept = item.DepartmentCode });
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not toggle ChecklistItem {ItemId} in ACADEXDb.", itemId);
            TempData["ErrorMessage"] = "Database unavailable. Run Database/ACADEX_Hosted.sql (or ACADEX.sql) first.";
        }

        return RedirectToAction(nameof(Index), new { dept = selectedCode });
    }

    private static string NormalizeDeptCode(string? dept)
    {
        if (string.IsNullOrWhiteSpace(dept))
        {
            return "CSE";
        }

        var upper = dept.Trim().ToUpperInvariant();
        return DepartmentChecklistSeed.DepartmentCatalog.Any(d => d.Code == upper) ? upper : "CSE";
    }
}
