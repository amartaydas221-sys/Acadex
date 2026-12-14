using System.ComponentModel.DataAnnotations;

namespace AcadexMvc.Models;

public class RoadmapMilestone
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public Student? Student { get; set; }

    public int StepOrder { get; set; }

    [Required, MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(400)]
    public string? Description { get; set; }

    [Range(0, 100)]
    public int ProgressPercent { get; set; }

    public bool IsCompleted { get; set; }
    public int EstimatedHours { get; set; } = 20;
}
