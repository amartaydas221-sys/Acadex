using System.ComponentModel.DataAnnotations;

namespace AcadexMvc.Models;

public class RoadmapRequest
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter your full name."), MaxLength(120)]
    public string StudentName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter a valid email address."), EmailAddress, MaxLength(160)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your major or field of study."), MaxLength(120)]
    public string CurrentMajor { get; set; } = string.Empty;

    [Required, MaxLength(60)]
    public string AcademicYear { get; set; } = "3rd Year";

    [Display(Name = "Target Career Path")]
    public int TargetCareerPathId { get; set; }
    public CareerPath? TargetCareerPath { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
