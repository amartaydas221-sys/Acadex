using AcadexMvc.Models;

namespace AcadexMvc.Models.ViewModels;

public class CoursesIndexViewModel
{
    public List<CseCourse> Courses { get; set; } = new();
    public List<string> Parts { get; set; } = new();
    public string? SelectedPart { get; set; }
    public string? SearchQuery { get; set; }
    public bool UsingDatabase { get; set; }
}
