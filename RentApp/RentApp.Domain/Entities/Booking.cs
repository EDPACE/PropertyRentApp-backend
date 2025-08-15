using System.ComponentModel.DataAnnotations;
using RentApp.Domain.Enums;

namespace RentApp.Domain.Entities;

public class Booking
{
    public Guid BookingId { get; set; }
    
    public Guid UserId { get; set; }
    public virtual User User { get; set; } = null!;
    
    public Guid PropertyId { get; set; }
    public virtual Property Property { get; set; } = null!;
    
    [Required]
    public DateTime JoiningDate { get; set; }
    
    [Range(1, 10)]
    public int NoOfPeople { get; set; }
    
    [Required]
    public LockInPeriod LockInPeriod { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal SecurityDepositAmount { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal RentAmount { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal TotalAmount { get; set; }
    
    [Required]
    public BookingStatus BookingStatus { get; set; } = BookingStatus.Pending;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
