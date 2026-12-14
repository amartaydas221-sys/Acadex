using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AcadexMvc.Models;

public class GraduateSubscription
{
    public int Id { get; set; }

    [Required, EmailAddress, MaxLength(160)]
    public string GraduateEmail { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string GraduateName { get; set; } = string.Empty;

    [Required, MaxLength(60)]
    public string PlanName { get; set; } = "Unlimited CV Drops";

    [Column(TypeName = "decimal(10,2)")]
    public decimal AmountUsd { get; set; } = 10.00m;

    [Required, MaxLength(40)]
    public string PaymentMethod { get; set; } = "Card";

    [Required, MaxLength(80)]
    public string PaymentReference { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
    public DateTime PurchasedAt { get; set; } = DateTime.UtcNow;
}
