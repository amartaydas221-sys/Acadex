using System.ComponentModel.DataAnnotations;

namespace AcadexMvc.Models;

public class CseCourse
{
    public int Id { get; set; }
    public int CourseNumber { get; set; }

    [Required, MaxLength(120)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string PartName { get; set; } = string.Empty;

    [Required, MaxLength(300)]
    public string MainObjective { get; set; } = string.Empty;

    [Required]
    public string AcademyTopics { get; set; } = string.Empty;

    [Required]
    public string OutsideAcademySkills { get; set; } = string.Empty;

    [Required]
    public string ToolsAndPlatforms { get; set; } = string.Empty;

    [Required]
    public string PracticalProjects { get; set; } = string.Empty;

    [Required, MaxLength(400)]
    public string ExpectedOutcome { get; set; } = string.Empty;

    public int RecommendedSemester { get; set; }
    public int? CareerPathId { get; set; }
    public CareerPath? CareerPath { get; set; }
}
