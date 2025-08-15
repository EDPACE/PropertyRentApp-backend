using RentApp.Infrastructure.ExternalServices;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace RentApp.Infrastructure.ExternalServices;

public class OtpService : IOtpService
{
    private readonly IDistributedCache _cache;
    private readonly IConfiguration _configuration;
    private readonly Random _random;

    public OtpService(IDistributedCache cache, IConfiguration configuration)
    {
        _cache = cache;
        _configuration = configuration;
        _random = new Random();
    }

    public async Task<string> GenerateOtpAsync(string mobileNumber)
    {
        // Generate 6-digit OTP
        var otp = _random.Next(100000, 999999).ToString();
        
        // Store OTP in cache with expiration (5 minutes)
        var cacheKey = $"OTP_{mobileNumber}";
        var otpData = new { Otp = otp, GeneratedAt = DateTime.UtcNow };
        var jsonData = JsonSerializer.Serialize(otpData);
        
        await _cache.SetStringAsync(cacheKey, jsonData, new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
        });

        return otp;
    }

    public async Task<bool> ValidateOtpAsync(string mobileNumber, string otp)
    {
        var cacheKey = $"OTP_{mobileNumber}";
        var cachedData = await _cache.GetStringAsync(cacheKey);
        
        if (string.IsNullOrEmpty(cachedData))
        {
            return false; // OTP expired or not found
        }

        try
        {
            var otpData = JsonSerializer.Deserialize<dynamic>(cachedData);
            var storedOtp = otpData.GetProperty("Otp").GetString();
            
            if (storedOtp == otp)
            {
                // Remove OTP from cache after successful validation
                await _cache.RemoveAsync(cacheKey);
                return true;
            }
        }
        catch
        {
            // If deserialization fails, consider OTP invalid
            return false;
        }

        return false;
    }

    public async Task<bool> SendOtpAsync(string mobileNumber, string otp)
    {
        try
        {
            // In a real application, this would integrate with an SMS service provider
            // For now, we'll simulate successful SMS sending
            
            // Mock SMS sending logic
            var smsSettings = _configuration.GetSection("Sms");
            var apiKey = smsSettings["ApiKey"];
            var apiSecret = smsSettings["ApiSecret"];
            
            if (string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(apiSecret))
            {
                // Log warning about missing SMS configuration
                // For development, we'll assume SMS was sent successfully
                return true;
            }

            // Here you would make an HTTP call to your SMS provider
            // Example: await _httpClient.PostAsync(smsEndpoint, smsContent);
            
            // For now, return true to simulate success
            return true;
        }
        catch (Exception)
        {
            // Log the exception
            return false;
        }
    }
}
