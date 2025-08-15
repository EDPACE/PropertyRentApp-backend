using System.ComponentModel.DataAnnotations;
using RentApp.Domain.Enums;

namespace RentApp.Domain.Entities;

public class Payment
{
    public Guid PaymentId { get; set; }
    
    public Guid BookingId { get; set; }
    public virtual Booking Booking { get; set; } = null!;
    
    [Range(0, double.MaxValue)]
    public decimal Amount { get; set; }
    
    [Required]
    public DateTime Date { get; set; } = DateTime.UtcNow;
    
    [Required]
    [MaxLength(100)]
    public string TransactionId { get; set; } = string.Empty;
    
    [Required]
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
