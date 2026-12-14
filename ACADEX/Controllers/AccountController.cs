using AcadexMvc.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AcadexMvc.Controllers;

public class AccountController : Controller
{
    private readonly AcadexDbContext _db;

    public AccountController(AcadexDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult SignIn() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SignIn(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            ModelState.AddModelError(string.Empty, "Please enter your student email (e.g. amartay@acadex.edu).");
            return View();
        }

        try
        {
            var student = await _db.Students
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Email == email.Trim());

            if (student != null)
            {
                TempData["StatusMessage"] = $"Signed in as {student.FullName}.";
                return RedirectToAction("Index", "Home", new { studentId = student.Id });
            }

            ModelState.AddModelError(string.Empty, "No student found with that email in ACADEXDb.");
        }
        catch
        {
            ModelState.AddModelError(string.Empty, "Could not reach SQL Server (ACADEXDb). Run Database/ACADEX.sql in SSMS first.");
        }

        return View();
    }
}
