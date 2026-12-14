using System.ComponentModel.DataAnnotations;

namespace AcadexMvc.Models;

public class InternshipVacancy
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public Company? Company { get; set; }

    [Required, MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string DepartmentCode { get; set; } = "CSE";

    [Required, MaxLength(40)]
    public string RoleType { get; set; } = "Internship";

    [Required, MaxLength(40)]
    public string WorkMode { get; set; } = "On-site";

    [Required, MaxLength(120)]
    public string Location { get; set; } = string.Empty;

    [MaxLength(80)]
    public string StipendOrSalary { get; set; } = "Paid Internship";

    [Required, MaxLength(300)]
    public string RequiredSkills { get; set; } = string.Empty;

    [Required, MaxLength(1200)]
    public string Description { get; set; } = string.Empty;

    public DateTime Deadline { get; set; } = DateTime.UtcNow.AddDays(30);
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<InternshipApplication> Applications { get; set; } = new List<InternshipApplication>();
}
