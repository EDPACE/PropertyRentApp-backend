namespace RentApp.Infrastructure.ExternalServices;

public interface IPaymentGatewayService
{
    Task<PaymentInitiationResult> InitiatePaymentAsync(decimal amount, string currency, string description);
    Task<PaymentStatusResult> CheckPaymentStatusAsync(string transactionId);
    Task<bool> ConfirmPaymentAsync(string transactionId);
}

public class PaymentInitiationResult
{
    public string TransactionId { get; set; } = string.Empty;
    public string PaymentUrl { get; set; } = string.Empty;
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
}

public class PaymentStatusResult
{
    public string Status { get; set; } = string.Empty;
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
}
