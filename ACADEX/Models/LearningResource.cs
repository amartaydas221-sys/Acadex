using System.ComponentModel.DataAnnotations;

namespace AcadexMvc.Models;

public class LearningResource
{
    public int Id { get; set; }
    public int DisplayOrder { get; set; }

    [Required, MaxLength(100)]
    public string Category { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string PlatformName { get; set; } = string.Empty;

    [Required, MaxLength(300)]
    public string Url { get; set; } = string.Empty;
}
