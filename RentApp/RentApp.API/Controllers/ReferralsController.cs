using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentApp.API.Models;
using RentApp.Application.DTOs;
using RentApp.Application.Interfaces;

namespace RentApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReferralsController : ControllerBase
{
    private readonly IReferralService _referralService;

    public ReferralsController(IReferralService referralService)
    {
        _referralService = referralService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<object>>> GetReferrals(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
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

            var referrals = await _referralService.GetUserReferralsAsync(userId);
            var earnings = await _referralService.GetUserEarningsAsync(userId);
            
            // Apply pagination to referrals
            var totalCount = referrals.Count();
            var pagedReferrals = referrals
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var result = new
            {
                Referrals = pagedReferrals,
                TotalEarnings = earnings,
                Pagination = new
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
                }
            };

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Data = result
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<object>
            {
                Success = false,
                Errors = new[] { "An error occurred while retrieving referrals." }
            });
        }
    }

    [HttpPost("withdraw")]
    public async Task<ActionResult<ApiResponse<object>>> WithdrawEarnings([FromBody] WithdrawEarningsRequest request)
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

            var result = await _referralService.WithdrawEarningsAsync(userId, request.Amount);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Data = new { 
                    message = "Withdrawal initiated successfully",
                    withdrawalId = result.WithdrawalId,
                    amount = result.Amount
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
                Errors = new[] { "An error occurred while processing withdrawal." }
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

public class WithdrawEarningsRequest
{
    public decimal Amount { get; set; }
}
