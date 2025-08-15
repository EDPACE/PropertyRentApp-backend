using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentApp.Application.DTOs;
using RentApp.Application.Interfaces;
using RentApp.Application.Specifications;
using RentApp.Domain.Enums;

namespace RentApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PropertiesController : ControllerBase
{
    private readonly IPropertyService _propertyService;

    public PropertiesController(IPropertyService propertyService)
    {
        _propertyService = propertyService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<object>>> GetProperties(
        [FromQuery] string? city,
        [FromQuery] PropertyType? propertyType,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] decimal? minRating,
        [FromQuery] bool? isAvailable,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        try
        {
            var properties = await _propertyService.GetAllPropertiesAsync();
            
            // Apply filters
            var filteredProperties = properties.AsQueryable();
            var spec = new PropertySpecification
            {
                City = city,
                PropertyType = propertyType,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                MinRating = minRating,
                IsAvailable = isAvailable
            };
            
            filteredProperties = spec.Apply(filteredProperties);

            // Apply pagination
            var totalCount = filteredProperties.Count();
            var pagedProperties = filteredProperties
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var result = new
            {
                Properties = pagedProperties,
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
                Errors = new[] { "An error occurred while retrieving properties." }
            });
        }
    }

    [HttpGet("search")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<object>>> SearchProperties(
        [FromQuery] string? street,
        [FromQuery] string? city,
        [FromQuery] string? pincode,
        [FromQuery] PropertyType? type,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        try
        {
            var properties = await _propertyService.SearchPropertiesAsync(street, city, pincode, type);
            
            // Apply pagination
            var totalCount = properties.Count();
            var pagedProperties = properties
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var result = new
            {
                Properties = pagedProperties,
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
                Errors = new[] { "An error occurred while searching properties." }
            });
        }
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<object>>> GetProperty(Guid id)
    {
        try
        {
            var property = await _propertyService.GetPropertyDetailsAsync(id);
            if (property == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Errors = new[] { "Property not found." }
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Data = property
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<object>
            {
                Success = false,
                Errors = new[] { "An error occurred while retrieving the property." }
            });
        }
    }

    [HttpPost("{id}/like")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<object>>> TogglePropertyLike(Guid id)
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

            var result = await _propertyService.TogglePropertyLikeAsync(id, userId);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Data = new { isLiked = result }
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
                Errors = new[] { "An error occurred while toggling property like." }
            });
        }
    }

    [HttpPost]
    [Authorize(Roles = "Owner,Admin")]
    public async Task<ActionResult<ApiResponse<PropertyDto>>> CreateProperty(CreatePropertyDto createPropertyDto)
    {
        try
        {
            var ownerId = GetCurrentUserId();
            if (ownerId == Guid.Empty)
            {
                return Unauthorized(new ApiResponse<PropertyDto>
                {
                    Success = false,
                    Errors = new[] { "User not authenticated." }
                });
            }

            var property = await _propertyService.CreatePropertyAsync(createPropertyDto, ownerId);

            return CreatedAtAction(nameof(GetProperty), new { id = property.PropertyId }, new ApiResponse<PropertyDto>
            {
                Success = true,
                Data = property
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiResponse<PropertyDto>
            {
                Success = false,
                Errors = new[] { ex.Message }
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<PropertyDto>
            {
                Success = false,
                Errors = new[] { "An error occurred while creating the property." }
            });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Owner,Admin")]
    public async Task<ActionResult<ApiResponse<PropertyDto>>> UpdateProperty(Guid id, CreatePropertyDto updatePropertyDto)
    {
        try
        {
            var property = await _propertyService.UpdatePropertyAsync(id, updatePropertyDto);

            return Ok(new ApiResponse<PropertyDto>
            {
                Success = true,
                Data = property
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiResponse<PropertyDto>
            {
                Success = false,
                Errors = new[] { ex.Message }
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<PropertyDto>
            {
                Success = false,
                Errors = new[] { "An error occurred while updating the property." }
            });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Owner,Admin")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteProperty(Guid id)
    {
        try
        {
            await _propertyService.DeletePropertyAsync(id);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Data = null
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
                Errors = new[] { "An error occurred while deleting the property." }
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
