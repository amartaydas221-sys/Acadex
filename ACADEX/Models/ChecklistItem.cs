using System.ComponentModel.DataAnnotations;

namespace AcadexMvc.Models;

public class ChecklistItem
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public Student? Student { get; set; }

    [Required, MaxLength(20)]
    public string DepartmentCode { get; set; } = "CSE";

    [Required, MaxLength(100)]
    public string Category { get; set; } = string.Empty;

    [Required, MaxLength(240)]
    public string Title { get; set; } = string.Empty;

    public bool IsCompleted { get; set; }
    public int DisplayOrder { get; set; }
}
