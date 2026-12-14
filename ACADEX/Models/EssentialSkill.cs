using System.ComponentModel.DataAnnotations;

namespace AcadexMvc.Models;

public class EssentialSkill
{
    public int Id { get; set; }
    public int DisplayOrder { get; set; }

    [Required, MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string BulletPoints { get; set; } = string.Empty;

    [MaxLength(260)]
    public string? ResourceUrl { get; set; }
}
