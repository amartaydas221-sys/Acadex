using System.ComponentModel.DataAnnotations;

namespace AcadexMvc.Models;

public class InternshipApplication
{
    public int Id { get; set; }
    public int VacancyId { get; set; }
    public InternshipVacancy? Vacancy { get; set; }

    [Required, MaxLength(120)]
    public string GraduateName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(160)]
    public string GraduateEmail { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string DepartmentCode { get; set; } = "CSE";

    [Required, MaxLength(260)]
    public string CvFileName { get; set; } = string.Empty;

    [Required, MaxLength(300)]
    public string CvStoredPath { get; set; } = string.Empty;

    [MaxLength(260)]
    public string? PortfolioUrl { get; set; }

    [MaxLength(600)]
    public string? CoverNote { get; set; }

    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
}
