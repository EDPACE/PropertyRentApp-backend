using System.ComponentModel.DataAnnotations;
using RentApp.Domain.Enums;

namespace RentApp.Domain.Entities;

public class Referral
{
    public Guid ReferralId { get; set; }
    
    public Guid ReferrerUserId { get; set; }
    public virtual User ReferrerUser { get; set; } = null!;
    
    public Guid ReferredUserId { get; set; }
    public virtual User ReferredUser { get; set; } = null!;
    
    [Required]
    public ReferralStatus Status { get; set; } = ReferralStatus.Shared;
    
    [Range(0, double.MaxValue)]
    public decimal EarnedAmount { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
