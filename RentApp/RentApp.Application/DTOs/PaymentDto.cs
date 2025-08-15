using RentApp.Domain.Enums;

namespace RentApp.Application.DTOs;

public class PaymentDto
{
    public Guid PaymentId { get; set; }
    public Guid BookingId { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string TransactionId { get; set; } = string.Empty;
    public PaymentStatus PaymentStatus { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
