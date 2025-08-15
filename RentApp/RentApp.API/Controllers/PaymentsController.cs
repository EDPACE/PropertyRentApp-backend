using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentApp.API.Models;
using RentApp.Application.DTOs;
using RentApp.Application.Interfaces;

namespace RentApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpPost("initiate")]
    public async Task<ActionResult<ApiResponse<object>>> InitiatePayment([FromBody] InitiatePaymentRequest request)
    {
        try
        {
            var userId = GetCurrentUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new ApiResponse<object>
                {
                    Success = false,
                    Errors = new[] { "User not authenticated." }
                });
            }

            var result = await _paymentService.InitiatePaymentAsync(request.BookingId, request.Amount, userId);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Data = new { 
                    paymentId = result.PaymentId,
                    transactionId = result.TransactionId,
                    paymentUrl = result.PaymentUrl
                }
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Errors = new[] { ex.Message }
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<object>
            {
                Success = false,
                Errors = new[] { "An error occurred while initiating payment." }
            });
        }
    }

    [HttpPost("confirm")]
    public async Task<ActionResult<ApiResponse<object>>> ConfirmPayment([FromBody] ConfirmPaymentRequest request)
    {
        try
        {
            var userId = GetCurrentUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new ApiResponse<object>
                {
                    Success = false,
                    Errors = new[] { "User not authenticated." }
                });
            }

            var result = await _paymentService.ConfirmPaymentAsync(request.PaymentId, request.TransactionId, userId);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Data = new { 
                    paymentStatus = result.PaymentStatus,
                    message = "Payment confirmed successfully"
                }
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Errors = new[] { ex.Message }
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<object>
            {
                Success = false,
                Errors = new[] { "An error occurred while confirming payment." }
            });
        }
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst("sub") ?? User.FindFirst("userId");
        if (userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId))
        {
            return userId;
        }
        return Guid.Empty;
    }
}

public class InitiatePaymentRequest
{
    public Guid BookingId { get; set; }
    public decimal Amount { get; set; }
}

public class ConfirmPaymentRequest
{
    public Guid PaymentId { get; set; }
    public string TransactionId { get; set; } = string.Empty;
}
