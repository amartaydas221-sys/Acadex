using AcadexMvc.Models;

namespace AcadexMvc.Models.ViewModels;

public class LandingPageViewModel
{
    public Student FeaturedStudent { get; set; } = new();
    public List<Student> SocialProofStudents { get; set; } = new();
    public List<RoadmapMilestone> Milestones { get; set; } = new();
    public List<SkillBreakdown> Skills { get; set; } = new();
    public string CareerMatchTitle { get; set; } = "Frontend Engineer";
    public int TotalStudentsCount { get; set; } = 2000;
    public bool UsingDatabase { get; set; }
}
