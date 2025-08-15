using RentApp.Application.DTOs;

namespace RentApp.Application.Interfaces;

public interface IPaymentService
{
    Task<PaymentInitiationResultDto> InitiatePaymentAsync(Guid bookingId, decimal amount, Guid userId);
    Task<PaymentConfirmationResultDto> ConfirmPaymentAsync(Guid paymentId, string transactionId, Guid userId);
}

public class PaymentInitiationResultDto
{
    public Guid PaymentId { get; set; }
    public string TransactionId { get; set; } = string.Empty;
    public string PaymentUrl { get; set; } = string.Empty;
}

public class PaymentConfirmationResultDto
{
    public string PaymentStatus { get; set; } = string.Empty;
}
