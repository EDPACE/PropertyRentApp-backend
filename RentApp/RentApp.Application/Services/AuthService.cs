using RentApp.Application.DTOs;
using RentApp.Application.Interfaces;
using RentApp.Domain.Entities;
using RentApp.Domain.Interfaces;
using RentApp.Infrastructure.ExternalServices;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace RentApp.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IOtpService _otpService;
    private readonly IConfiguration _configuration;

    public AuthService(IUserRepository userRepository, IOtpService otpService, IConfiguration configuration)
    {
        _userRepository = userRepository;
        _otpService = otpService;
        _configuration = configuration;
    }

    public async Task<string> SendOtpAsync(string countryCode, string mobileNumber)
    {
        // Generate OTP
        var otp = await _otpService.GenerateOtpAsync(mobileNumber);
        
        // Send OTP via SMS
        var sent = await _otpService.SendOtpAsync(mobileNumber, otp);
        
        if (!sent)
        {
            throw new InvalidOperationException("Failed to send OTP. Please try again.");
        }

        return "OTP sent successfully to your mobile number.";
    }

    public async Task<AuthResultDto> VerifyOtpAsync(string mobileNumber, string otp)
    {
        // Validate OTP
        var isValid = await _otpService.ValidateOtpAsync(mobileNumber, otp);
        
        if (!isValid)
        {
            throw new InvalidOperationException("Invalid OTP. Please try again.");
        }

        // Find or create user
        var user = await FindOrCreateUserAsync(mobileNumber);
        
        // Generate JWT token
        var token = GenerateJwtToken(user);
        
        // Map to DTO
        var userProfile = new UserDto
        {
            UserId = user.UserId,
            Name = user.Name,
            CountryCode = user.CountryCode,
            MobileNumber = user.MobileNumber,
            Email = user.Email,
            UserType = user.UserType,
            IsActive = user.IsActive
        };

        return new AuthResultDto
        {
            Token = token,
            UserProfile = userProfile
        };
    }

    private async Task<User> FindOrCreateUserAsync(string mobileNumber)
    {
        var existingUser = await _userRepository.GetByMobileNumberAsync(mobileNumber);
        
        if (existingUser != null)
        {
            return existingUser;
        }

        // Create new user
        var newUser = new User
        {
            UserId = Guid.NewGuid(),
            MobileNumber = mobileNumber,
            UserType = Domain.Enums.UserType.Tenant, // Default to Tenant
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _userRepository.AddAsync(newUser);
        await _userRepository.SaveChangesAsync();
        
        return newUser;
    }

    private string GenerateJwtToken(User user)
    {
        var jwtSettings = _configuration.GetSection("Jwt");
        var key = Encoding.ASCII.GetBytes(jwtSettings["Secret"] ?? "DefaultSecretKey12345678901234567890");
        
        var tokenHandler = new JwtSecurityTokenHandler();
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim("sub", user.UserId.ToString()),
                new Claim("userId", user.UserId.ToString()),
                new Claim("mobileNumber", user.MobileNumber),
                new Claim("userType", user.UserType.ToString()),
                new Claim("name", user.Name ?? string.Empty)
            }),
            Expires = DateTime.UtcNow.AddDays(7),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}
