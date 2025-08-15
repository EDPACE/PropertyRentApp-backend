using RentApp.Application.DTOs;

namespace RentApp.Application.Interfaces;

public interface IPropertyService
{
    Task<IEnumerable<PropertyDto>> GetAllPropertiesAsync();
    Task<PropertyDto?> GetPropertyByIdAsync(Guid id);
    Task<PropertyDetailsDto?> GetPropertyDetailsAsync(Guid id);
    Task<IEnumerable<PropertyDto>> SearchPropertiesAsync(string? street, string? city, string? pincode, PropertyType? type);
    Task<PropertyDto> CreatePropertyAsync(CreatePropertyDto createPropertyDto, Guid ownerId);
    Task<PropertyDto> UpdatePropertyAsync(Guid id, CreatePropertyDto updatePropertyDto);
    Task DeletePropertyAsync(Guid id);
    Task<IEnumerable<PropertyDto>> GetPropertiesByOwnerAsync(Guid ownerId);
    Task<bool> TogglePropertyLikeAsync(Guid propertyId, Guid userId);
}

public class PropertyDetailsDto : PropertyDto
{
    public List<string> Images { get; set; } = new List<string>();
    public List<string> Amenities { get; set; } = new List<string>();
    public List<string> Rules { get; set; } = new List<string>();
    public bool IsLikedByUser { get; set; }
}
