using RentApp.Application.DTOs;
using RentApp.Application.Interfaces;
using RentApp.Domain.Entities;
using RentApp.Domain.Interfaces;
using RentApp.Domain.Enums;
using AutoMapper;

namespace RentApp.Application.Services;

public class PropertyService : IPropertyService
{
    private readonly IPropertyRepository _propertyRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public PropertyService(
        IPropertyRepository propertyRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _propertyRepository = propertyRepository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<PropertyDto>> GetAllPropertiesAsync()
    {
        var properties = await _propertyRepository.GetAvailablePropertiesAsync();
        return properties.Select(MapToDto);
    }

    public async Task<PropertyDto?> GetPropertyByIdAsync(Guid id)
    {
        var property = await _propertyRepository.GetByIdWithDetailsAsync(id);
        return property != null ? MapToDto(property) : null;
    }

    public async Task<PropertyDetailsDto?> GetPropertyDetailsAsync(Guid id)
    {
        var property = await _propertyRepository.GetByIdWithDetailsAsync(id);
        if (property == null) return null;

        var propertyDetailsDto = _mapper.Map<PropertyDetailsDto>(property);
        propertyDetailsDto.OwnerName = property.Owner.Name;
        
        // Mock data for images, amenities, and rules (in real app, these would come from separate entities)
        propertyDetailsDto.Images = new List<string> { "image1.jpg", "image2.jpg", "image3.jpg" };
        propertyDetailsDto.Amenities = new List<string> { "WiFi", "Parking", "Gym", "Swimming Pool" };
        propertyDetailsDto.Rules = new List<string> { "No pets allowed", "No smoking", "Quiet hours 10 PM - 7 AM" };
        propertyDetailsDto.IsLikedByUser = false; // This would be determined by user's like status

        return propertyDetailsDto;
    }

    public async Task<IEnumerable<PropertyDto>> SearchPropertiesAsync(string? street, string? city, string? pincode, PropertyType? type)
    {
        var properties = await _propertyRepository.GetAvailablePropertiesAsync();
        
        var filteredProperties = properties.AsQueryable();

        if (!string.IsNullOrEmpty(street))
        {
            filteredProperties = filteredProperties.Where(p => p.StreetName.Contains(street, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrEmpty(city))
        {
            filteredProperties = filteredProperties.Where(p => p.City.Contains(city, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrEmpty(pincode))
        {
            filteredProperties = filteredProperties.Where(p => p.CompleteAddress.Contains(pincode, StringComparison.OrdinalIgnoreCase));
        }

        if (type.HasValue)
        {
            filteredProperties = filteredProperties.Where(p => p.PropertyType == type.Value);
        }

        return filteredProperties.Select(MapToDto);
    }

    public async Task<PropertyDto> CreatePropertyAsync(CreatePropertyDto createPropertyDto, Guid ownerId)
    {
        var owner = await _userRepository.GetAsync(u => u.UserId == ownerId);
        if (owner == null)
        {
            throw new ArgumentException("Owner not found.");
        }

        var property = new Property
        {
            PropertyId = Guid.NewGuid(),
            Name = createPropertyDto.Name,
            StreetName = createPropertyDto.StreetName,
            City = createPropertyDto.City,
            PropertyType = createPropertyDto.PropertyType,
            Price = createPropertyDto.Price,
            Rating = 0, // New properties start with 0 rating
            CompleteAddress = createPropertyDto.CompleteAddress,
            LocationLink = createPropertyDto.LocationLink,
            OwnerId = ownerId,
            IsAvailable = true,
            CreatedAt = DateTime.UtcNow
        };

        await _propertyRepository.AddAsync(property);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(property);
    }

    public async Task<PropertyDto> UpdatePropertyAsync(Guid id, CreatePropertyDto updatePropertyDto)
    {
        var property = await _propertyRepository.GetAsync(p => p.PropertyId == id);
        if (property == null)
        {
            throw new ArgumentException("Property not found.");
        }

        property.Name = updatePropertyDto.Name;
        property.StreetName = updatePropertyDto.StreetName;
        property.City = updatePropertyDto.City;
        property.PropertyType = updatePropertyDto.PropertyType;
        property.Price = updatePropertyDto.Price;
        property.CompleteAddress = updatePropertyDto.CompleteAddress;
        property.LocationLink = updatePropertyDto.LocationLink;
        property.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync();

        return MapToDto(property);
    }

    public async Task DeletePropertyAsync(Guid id)
    {
        var property = await _propertyRepository.GetAsync(p => p.PropertyId == id);
        if (property == null)
        {
            throw new ArgumentException("Property not found.");
        }

        await _propertyRepository.DeleteAsync(property);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<IEnumerable<PropertyDto>> GetPropertiesByOwnerAsync(Guid ownerId)
    {
        var properties = await _propertyRepository.GetPropertiesByOwnerAsync(ownerId);
        return properties.Select(MapToDto);
    }

    public async Task<bool> TogglePropertyLikeAsync(Guid propertyId, Guid userId)
    {
        var property = await _propertyRepository.GetAsync(p => p.PropertyId == propertyId);
        if (property == null)
        {
            throw new ArgumentException("Property not found.");
        }

        var user = await _userRepository.GetAsync(u => u.UserId == userId);
        if (user == null)
        {
            throw new ArgumentException("User not found.");
        }

        // For now, we'll just return a mock like status
        // In a real application, you would have a PropertyLike entity to track likes
        // and return the actual like status
        return true; // Mock implementation
    }

    private PropertyDto MapToDto(Property property)
    {
        return new PropertyDto
        {
            PropertyId = property.PropertyId,
            Name = property.Name,
            StreetName = property.StreetName,
            City = property.City,
            PropertyType = property.PropertyType,
            Price = property.Price,
            Rating = property.Rating,
            CompleteAddress = property.CompleteAddress,
            LocationLink = property.LocationLink,
            OwnerId = property.OwnerId,
            OwnerName = property.Owner.Name,
            IsAvailable = property.IsAvailable,
            CreatedAt = property.CreatedAt
        };
    }
}
