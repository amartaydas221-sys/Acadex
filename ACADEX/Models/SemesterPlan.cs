using System.ComponentModel.DataAnnotations;

namespace AcadexMvc.Models;

public class SemesterPlan
{
    public int Id { get; set; }
    public int SemesterNumber { get; set; }

    [Required, MaxLength(160)]
    public string AcademicFoundation { get; set; } = string.Empty;

    [Required]
    public string ExtracurricularFocus { get; set; } = string.Empty;
}
