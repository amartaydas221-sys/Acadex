using System.ComponentModel.DataAnnotations;

namespace AcadexMvc.Models;

public class Department
{
    public int Id { get; set; }

    [Required, MaxLength(20)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string Slug { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string Category { get; set; } = string.Empty;

    [Required, MaxLength(400)]
    public string Summary { get; set; } = string.Empty;

    [Required]
    public string CareerDirections { get; set; } = string.Empty;

    [Required]
    public string PortfolioEvidence { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? SafetyNote { get; set; }

    public int DisplayOrder { get; set; }

    public ICollection<DepartmentTrack> Tracks { get; set; } = new List<DepartmentTrack>();
}
