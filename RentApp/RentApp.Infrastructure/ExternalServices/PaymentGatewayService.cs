using RentApp.Infrastructure.ExternalServices;
using Microsoft.Extensions.Configuration;
using System.Text;
using System.Text.Json;

namespace RentApp.Infrastructure.ExternalServices;

public class PaymentGatewayService : IPaymentGatewayService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public PaymentGatewayService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<PaymentInitiationResult> InitiatePaymentAsync(decimal amount, string currency, string description)
    {
        try
        {
            // Get payment gateway configuration
            var paymentSettings = _configuration.GetSection("PaymentGateway");
            var apiKey = paymentSettings["ApiKey"];
            var apiSecret = paymentSettings["ApiSecret"];
            var baseUrl = paymentSettings["BaseUrl"];

            if (string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(apiSecret) || string.IsNullOrEmpty(baseUrl))
            {
                // For development, return mock response
                return new PaymentInitiationResult
                {
                    TransactionId = GenerateMockTransactionId(),
                    PaymentUrl = "https://mock-payment-gateway.com/pay",
                    Success = true
                };
            }

            // Prepare payment request
            var paymentRequest = new
            {
                amount = amount,
                currency = currency,
                description = description,
                return_url = paymentSettings["ReturnUrl"],
                cancel_url = paymentSettings["CancelUrl"]
            };

            var jsonContent = JsonSerializer.Serialize(paymentRequest);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            // Add authentication headers
            _httpClient.DefaultRequestHeaders.Add("X-API-Key", apiKey);
            _httpClient.DefaultRequestHeaders.Add("X-API-Secret", apiSecret);

            // Make API call to payment gateway
            var response = await _httpClient.PostAsync($"{baseUrl}/payments/initiate", content);
            
            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                var paymentResponse = JsonSerializer.Deserialize<dynamic>(responseContent);
                
                return new PaymentInitiationResult
                {
                    TransactionId = paymentResponse.GetProperty("transaction_id").GetString(),
                    PaymentUrl = paymentResponse.GetProperty("payment_url").GetString(),
                    Success = true
                };
            }
            else
            {
                return new PaymentInitiationResult
                {
                    Success = false,
                    ErrorMessage = $"Payment gateway error: {response.StatusCode}"
                };
            }
        }
        catch (Exception ex)
        {
            return new PaymentInitiationResult
            {
                Success = false,
                ErrorMessage = $"Payment initiation failed: {ex.Message}"
            };
        }
    }

    public async Task<PaymentStatusResult> CheckPaymentStatusAsync(string transactionId)
    {
        try
        {
            var paymentSettings = _configuration.GetSection("PaymentGateway");
            var apiKey = paymentSettings["ApiKey"];
            var apiSecret = paymentSettings["ApiSecret"];
            var baseUrl = paymentSettings["BaseUrl"];

            if (string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(apiSecret) || string.IsNullOrEmpty(baseUrl))
            {
                // For development, return mock response
                return new PaymentStatusResult
                {
                    Status = "success",
                    Success = true
                };
            }

            // Add authentication headers
            _httpClient.DefaultRequestHeaders.Add("X-API-Key", apiKey);
            _httpClient.DefaultRequestHeaders.Add("X-API-Secret", apiSecret);

            // Check payment status
            var response = await _httpClient.GetAsync($"{baseUrl}/payments/{transactionId}/status");
            
            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                var statusResponse = JsonSerializer.Deserialize<dynamic>(responseContent);
                
                return new PaymentStatusResult
                {
                    Status = statusResponse.GetProperty("status").GetString(),
                    Success = true
                };
            }
            else
            {
                return new PaymentStatusResult
                {
                    Success = false,
                    ErrorMessage = $"Failed to check payment status: {response.StatusCode}"
                };
            }
        }
        catch (Exception ex)
        {
            return new PaymentStatusResult
            {
                Success = false,
                ErrorMessage = $"Payment status check failed: {ex.Message}"
            };
        }
    }

    public async Task<bool> ConfirmPaymentAsync(string transactionId)
    {
        try
        {
            var paymentSettings = _configuration.GetSection("PaymentGateway");
            var apiKey = paymentSettings["ApiKey"];
            var apiSecret = paymentSettings["ApiSecret"];
            var baseUrl = paymentSettings["BaseUrl"];

            if (string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(apiSecret) || string.IsNullOrEmpty(baseUrl))
            {
                // For development, return mock success
                return true;
            }

            // Add authentication headers
            _httpClient.DefaultRequestHeaders.Add("X-API-Key", apiKey);
            _httpClient.DefaultRequestHeaders.Add("X-API-Secret", apiSecret);

            // Confirm payment
            var response = await _httpClient.PostAsync($"{baseUrl}/payments/{transactionId}/confirm", null);
            return response.IsSuccessStatusCode;
        }
        catch (Exception)
        {
            return false;
        }
    }

    private string GenerateMockTransactionId()
    {
        return $"TXN_{DateTime.UtcNow:yyyyMMddHHmmss}_{Guid.NewGuid().ToString("N")[..8]}";
    }
}
