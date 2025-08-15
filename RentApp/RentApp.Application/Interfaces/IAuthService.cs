using RentApp.Application.DTOs;

namespace RentApp.Application.Interfaces;

public interface IAuthService
{
    Task<string> SendOtpAsync(string countryCode, string mobileNumber);
    Task<AuthResultDto> VerifyOtpAsync(string mobileNumber, string otp);
}

public class AuthResultDto
{
    public string Token { get; set; } = string.Empty;
    public UserDto UserProfile { get; set; } = null!;
}
