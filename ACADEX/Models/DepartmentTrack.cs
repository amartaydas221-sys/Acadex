using System.ComponentModel.DataAnnotations;

namespace AcadexMvc.Models;

public class DepartmentTrack
{
    public int Id { get; set; }
    public int DepartmentId { get; set; }
    public Department? Department { get; set; }

    [Required, MaxLength(8)]
    public string TrackCode { get; set; } = string.Empty;

    [Required, MaxLength(160)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string LearnTopics { get; set; } = string.Empty;

    [Required]
    public string ToolsAndPlatforms { get; set; } = string.Empty;

    [Required]
    public string Projects { get; set; } = string.Empty;

    [MaxLength(400)]
    public string? TrackNote { get; set; }

    public int DisplayOrder { get; set; }
}
