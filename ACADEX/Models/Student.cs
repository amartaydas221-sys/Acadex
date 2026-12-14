using System.ComponentModel.DataAnnotations;

namespace AcadexMvc.Models;

public class Student
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required, MaxLength(60)]
    public string FirstName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(160)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(4)]
    public string Initials { get; set; } = string.Empty;

    [MaxLength(12)]
    public string AvatarBgHex { get; set; } = "#FDE4CF";

    [MaxLength(12)]
    public string AvatarTextHex { get; set; } = "#B45309";

    public int CareerPathId { get; set; }
    public CareerPath? CareerPath { get; set; }

    public int CareerMatchPercent { get; set; }
    public int WeeklyProgressPercent { get; set; }
    public int LearningStreakDays { get; set; }
    public int SkillScore { get; set; }
    public int SkillScoreDeltaPercent { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<RoadmapMilestone> RoadmapMilestones { get; set; } = new List<RoadmapMilestone>();
    public ICollection<SkillBreakdown> SkillBreakdowns { get; set; } = new List<SkillBreakdown>();
}
