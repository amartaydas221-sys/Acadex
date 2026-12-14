using AcadexMvc.Models;

namespace AcadexMvc.Models.ViewModels;

public class DepartmentsIndexViewModel
{
    public List<Department> Departments { get; set; } = new();
    public string? SearchQuery { get; set; }
    public string? SelectedCategory { get; set; }
    public List<string> Categories { get; set; } = new();
    public bool UsingDatabase { get; set; }
}
