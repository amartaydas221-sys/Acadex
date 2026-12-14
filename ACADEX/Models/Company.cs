using System.ComponentModel.DataAnnotations;

namespace AcadexMvc.Models;

public class Company
{
    public int Id { get; set; }

    [Required, MaxLength(140)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string IndustrySector { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string Location { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(160)]
    public string ContactEmail { get; set; } = string.Empty;

    [MaxLength(240)]
    public string? WebsiteUrl { get; set; }

    public bool IsVerifiedAuthority { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<InternshipVacancy> Vacancies { get; set; } = new List<InternshipVacancy>();
}
