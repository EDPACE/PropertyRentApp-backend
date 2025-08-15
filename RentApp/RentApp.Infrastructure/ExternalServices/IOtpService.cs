namespace RentApp.Infrastructure.ExternalServices;

public interface IOtpService
{
    Task<string> GenerateOtpAsync(string mobileNumber);
    Task<bool> ValidateOtpAsync(string mobileNumber, string otp);
    Task<bool> SendOtpAsync(string mobileNumber, string otp);
}
