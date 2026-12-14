using AcadexMvc.Models;

namespace AcadexMvc.Models.ViewModels;

public class HowItWorksViewModel
{
    public List<SemesterPlan> Semesters { get; set; } = new();
    public bool UsingDatabase { get; set; }
}
