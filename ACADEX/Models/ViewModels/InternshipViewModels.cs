using System.ComponentModel.DataAnnotations;
using AcadexMvc.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AcadexMvc.Models.ViewModels;

public class InternshipsIndexViewModel
{
    public List<InternshipVacancy> Vacancies { get; set; } = new();
    public List<Company> Companies { get; set; } = new();
    public string? SelectedDepartment { get; set; }
    public string? SelectedRoleType { get; set; }
    public string? SearchQuery { get; set; }
    public string? GraduateEmail { get; set; }
    public int CvDropsUsed { get; set; }
    public int FreeDropsLimit { get; set; } = 2;
    public bool HasActiveSubscription { get; set; }
    public bool UsingDatabase { get; set; }
}

public class VacancyDetailsViewModel
{
    public InternshipVacancy Vacancy { get; set; } = new();
    public DropCvInput Input { get; set; } = new();
    public int CvDropsUsed { get; set; }
    public int FreeDropsLimit { get; set; } = 2;
    public bool HasActiveSubscription { get; set; }
    public bool RequiresSubscription => !HasActiveSubscription && CvDropsUsed >= FreeDropsLimit;
    public bool AlreadyAppliedToThisVacancy { get; set; }
    public bool UsingDatabase { get; set; }
}

public class DropCvInput
{
    public int VacancyId { get; set; }

    [Required(ErrorMessage = "Please enter your full name."), MaxLength(120)]
    public string GraduateName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your graduate email."), EmailAddress, MaxLength(160)]
    public string GraduateEmail { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string DepartmentCode { get; set; } = "CSE";

    public IFormFile? CvFile { get; set; }

    [MaxLength(260)]
    public string? PortfolioUrl { get; set; }

    [MaxLength(600)]
    public string? CoverNote { get; set; }
}

public class PostVacancyViewModel
{
    public int? SelectedCompanyId { get; set; }
    public List<SelectListItem> ExistingCompanies { get; set; } = new();

    // Optional new company fields when posting as a new company
    [MaxLength(140)]
    public string? NewCompanyName { get; set; }

    [MaxLength(100)]
    public string? NewCompanySector { get; set; }

    [MaxLength(120)]
    public string? NewCompanyLocation { get; set; }

    [EmailAddress, MaxLength(160)]
    public string? NewCompanyEmail { get; set; }

    [MaxLength(240)]
    public string? NewCompanyWebsite { get; set; }

    public InternshipVacancy Vacancy { get; set; } = new();
    public List<InternshipVacancy> RecentVacancies { get; set; } = new();
    public bool UsingDatabase { get; set; }
}

public class SubscribeViewModel
{
    [Required(ErrorMessage = "Please enter your full name."), MaxLength(120)]
    public string GraduateName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your email."), EmailAddress, MaxLength(160)]
    public string GraduateEmail { get; set; } = string.Empty;

    [Required]
    public string PaymentMethod { get; set; } = "Visa / Mastercard";

    [MaxLength(40)]
    public string? CardLast4OrAccount { get; set; }

    public int? ReturnVacancyId { get; set; }
    public int CvDropsUsed { get; set; }
    public bool AlreadySubscribed { get; set; }
    public decimal SubscriptionPriceUsd { get; set; } = 10.00m;
}
