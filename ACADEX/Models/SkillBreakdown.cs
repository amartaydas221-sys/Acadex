using System.ComponentModel.DataAnnotations;

namespace AcadexMvc.Models;

public class SkillBreakdown
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public Student? Student { get; set; }

    [Required, MaxLength(100)]
    public string SkillName { get; set; } = string.Empty;

    [Range(0, 100)]
    public int ProficiencyPercent { get; set; }

    [Required, MaxLength(12)]
    public string BarColorHex { get; set; } = "#10B981";

    public int DisplayOrder { get; set; }
}
