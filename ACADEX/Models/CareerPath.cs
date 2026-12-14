using System.ComponentModel.DataAnnotations;

namespace AcadexMvc.Models;

public class CareerPath
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string Slug { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string Category { get; set; } = string.Empty;

    [Required, MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    public int MatchBaselinePercent { get; set; } = 85;

    [MaxLength(400)]
    public string RelevantCourses { get; set; } = string.Empty;

    [MaxLength(400)]
    public string AdditionalLearning { get; set; } = string.Empty;

    [MaxLength(250)]
    public string PortfolioTarget { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Student> Students { get; set; } = new List<Student>();
    public ICollection<RoadmapRequest> RoadmapRequests { get; set; } = new List<RoadmapRequest>();
    public ICollection<CseCourse> Courses { get; set; } = new List<CseCourse>();
}
