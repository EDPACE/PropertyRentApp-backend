using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentApp.API.Models;
using RentApp.Application.DTOs;
using RentApp.Application.Interfaces;

namespace RentApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReviewsController : ControllerBase
{
    private readonly IReviewService _reviewService;

    public ReviewsController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<ReviewDto>>> AddReview([FromBody] CreateReviewDto createReviewDto)
    {
        try
        {
            var userId = GetCurrentUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new ApiResponse<ReviewDto>
                {
                    Success = false,
                    Errors = new[] { "User not authenticated." }
                });
            }

            var review = await _reviewService.CreateReviewAsync(createReviewDto, userId);

            return Ok(new ApiResponse<ReviewDto>
            {
                Success = true,
                Data = review
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiResponse<ReviewDto>
            {
                Success = false,
                Errors = new[] { ex.Message }
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<ReviewDto>
            {
                Success = false,
                Errors = new[] { "An error occurred while creating the review." }
            });
        }
    }

    [HttpGet("{propertyId}")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<object>>> GetPropertyReviews(
        Guid propertyId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        try
        {
            var reviews = await _reviewService.GetPropertyReviewsAsync(propertyId);
            
            // Apply pagination
            var totalCount = reviews.Count();
            var pagedReviews = reviews
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var result = new
            {
                Reviews = pagedReviews,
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
                Errors = new[] { "An error occurred while retrieving property reviews." }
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
