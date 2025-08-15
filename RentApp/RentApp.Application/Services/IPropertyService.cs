using RentApp.Application.DTOs;

namespace RentApp.Application.Services;

public interface IPropertyService
{
    Task<IEnumerable<PropertyDto>> GetAllPropertiesAsync();
    Task<PropertyDto?> GetPropertyByIdAsync(Guid id);
    Task<PropertyDto> CreatePropertyAsync(CreatePropertyDto createPropertyDto, Guid ownerId);
    Task<PropertyDto> UpdatePropertyAsync(Guid id, CreatePropertyDto updatePropertyDto);
    Task DeletePropertyAsync(Guid id);
    Task<IEnumerable<PropertyDto>> GetPropertiesByOwnerAsync(Guid ownerId);
}