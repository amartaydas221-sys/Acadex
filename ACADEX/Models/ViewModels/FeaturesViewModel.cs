using AcadexMvc.Models;

namespace AcadexMvc.Models.ViewModels;

public class FeaturesViewModel
{
    public List<EssentialSkill> EssentialSkills { get; set; } = new();
    public List<LearningResource> Resources { get; set; } = new();
    public List<string> DepartmentFilters { get; set; } = new();
    public string? SelectedDepartment { get; set; }
    public bool UsingDatabase { get; set; }
}
