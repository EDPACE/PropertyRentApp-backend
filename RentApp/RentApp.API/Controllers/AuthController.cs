using Microsoft.AspNetCore.Mvc;
using RentApp.API.Models;
using RentApp.Application.DTOs;
using RentApp.Application.Interfaces;
using RentApp.Domain.Enums;

namespace RentApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("send-otp")]
    public async Task<ActionResult<ApiResponse<object>>> SendOtp([FromBody] SendOtpRequest request)
    {
        try
        {
            var result = await _authService.SendOtpAsync(request.CountryCode, request.MobileNumber);
            
            return Ok(new ApiResponse<object>
            {
                Success = true,
                Data = new { message = result }
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Errors = new[] { ex.Message }
            });
        }
    }

    [HttpPost("verify-otp")]
    public async Task<ActionResult<ApiResponse<object>>> VerifyOtp([FromBody] VerifyOtpRequest request)
    {
        try
        {
            var result = await _authService.VerifyOtpAsync(request.MobileNumber, request.Otp);
            
            return Ok(new ApiResponse<object>
            {
                Success = true,
                Data = new { token = result.Token, userProfile = result.UserProfile }
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Errors = new[] { ex.Message }
            });
        }
    }
}

public class SendOtpRequest
{
    public string CountryCode { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
}

public class VerifyOtpRequest
{
    public string MobileNumber { get; set; } = string.Empty;
    public string Otp { get; set; } = string.Empty;
}
