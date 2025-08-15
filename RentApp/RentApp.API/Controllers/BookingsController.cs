using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentApp.API.Models;
using RentApp.Application.DTOs;
using RentApp.Application.Interfaces;

namespace RentApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingsController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<BookingDto>>> CreateBooking([FromBody] CreateBookingDto createBookingDto)
    {
        try
        {
            var userId = GetCurrentUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new ApiResponse<BookingDto>
                {
                    Success = false,
                    Errors = new[] { "User not authenticated." }
                });
            }

            var booking = await _bookingService.CreateBookingAsync(createBookingDto, userId);

            return CreatedAtAction(nameof(GetBooking), new { id = booking.BookingId }, new ApiResponse<BookingDto>
            {
                Success = true,
                Data = booking
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiResponse<BookingDto>
            {
                Success = false,
                Errors = new[] { ex.Message }
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<BookingDto>
            {
                Success = false,
                Errors = new[] { "An error occurred while creating the booking." }
            });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<BookingDto>>> GetBooking(Guid id)
    {
        try
        {
            var userId = GetCurrentUserId();
            var booking = await _bookingService.GetBookingByIdAsync(id, userId);
            
            if (booking == null)
            {
                return NotFound(new ApiResponse<BookingDto>
                {
                    Success = false,
                    Errors = new[] { "Booking not found." }
                });
            }

            return Ok(new ApiResponse<BookingDto>
            {
                Success = true,
                Data = booking
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<BookingDto>
            {
                Success = false,
                Errors = new[] { "An error occurred while retrieving the booking." }
            });
        }
    }

    [HttpGet("user")]
    public async Task<ActionResult<ApiResponse<object>>> GetUserBookings(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        try
        {
            var userId = GetCurrentUserId();
            var bookings = await _bookingService.GetUserBookingsAsync(userId);
            
            // Apply pagination
            var totalCount = bookings.Count();
            var pagedBookings = bookings
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var result = new
            {
                Bookings = pagedBookings,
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
                Errors = new[] { "An error occurred while retrieving user bookings." }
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
