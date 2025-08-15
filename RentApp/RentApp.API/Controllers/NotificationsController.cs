using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentApp.API.Models;
using RentApp.Application.DTOs;
using RentApp.Application.Interfaces;

namespace RentApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _notificationService;

    public NotificationsController(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<object>>> GetNotifications(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] bool? isRead = null)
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

            var notifications = await _notificationService.GetUserNotificationsAsync(userId, isRead);
            
            // Apply pagination
            var totalCount = notifications.Count();
            var pagedNotifications = notifications
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var result = new
            {
                Notifications = pagedNotifications,
                UnreadCount = await _notificationService.GetUnreadCountAsync(userId),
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
                Errors = new[] { "An error occurred while retrieving notifications." }
            });
        }
    }

    [HttpPost("{id}/mark-read")]
    public async Task<ActionResult<ApiResponse<object>>> MarkNotificationAsRead(Guid id)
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

            await _notificationService.MarkAsReadAsync(id, userId);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Data = new { message = "Notification marked as read" }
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
                Errors = new[] { "An error occurred while marking notification as read." }
            });
        }
    }

    [HttpPost("mark-all-read")]
    public async Task<ActionResult<ApiResponse<object>>> MarkAllNotificationsAsRead()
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

            await _notificationService.MarkAllAsReadAsync(userId);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Data = new { message = "All notifications marked as read" }
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<object>
            {
                Success = false,
                Errors = new[] { "An error occurred while marking all notifications as read." }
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
