using AcadexMvc.Models;

namespace AcadexMvc.Models.ViewModels;

public class DepartmentChecklistSummary
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int CompletedCount { get; set; }
    public int TotalCount { get; set; }
    public int Percent => TotalCount == 0 ? 0 : (int)Math.Round(CompletedCount * 100.0 / TotalCount);
}

public class ChecklistViewModel
{
    public Student Student { get; set; } = new();
    public string SelectedDepartmentCode { get; set; } = "CSE";
    public string SelectedDepartmentName { get; set; } = "Computer Science and Engineering";
    public List<DepartmentChecklistSummary> Departments { get; set; } = new();
    public List<ChecklistItem> Items { get; set; } = new();
    public bool UsingDatabase { get; set; }
    public int CompletedCount => Items.Count(i => i.IsCompleted);
    public int TotalCount => Items.Count;
    public int CompletionPercent => TotalCount == 0 ? 0 : (int)Math.Round(CompletedCount * 100.0 / TotalCount);
}
