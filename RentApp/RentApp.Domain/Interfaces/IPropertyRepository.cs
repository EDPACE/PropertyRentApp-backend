using RentApp.Domain.Entities;
using RentApp.Domain.Enums;

namespace RentApp.Domain.Interfaces;

public interface IPropertyRepository : IRepository<Property>
{
    Task<Property?> GetByIdWithDetailsAsync(Guid id);
    Task<IEnumerable<Property>> GetPropertiesByOwnerAsync(Guid ownerId);
    Task<IEnumerable<Property>> GetAvailablePropertiesAsync();
    Task<IEnumerable<Property>> GetPropertiesByTypeAsync(PropertyType propertyType);
    Task<IEnumerable<Property>> GetPropertiesByPriceRangeAsync(decimal minPrice, decimal maxPrice);
    Task<IEnumerable<Property>> GetPropertiesByLocationAsync(string city, string? street = null);
    Task<IEnumerable<Property>> GetTopRatedPropertiesAsync(int count = 10);
    Task<IEnumerable<Property>> GetRecentlyAddedPropertiesAsync(int count = 10);
    Task<IEnumerable<Property>> SearchPropertiesAsync(string searchTerm);
    Task<decimal> GetAveragePriceByTypeAsync(PropertyType propertyType);
    Task<int> GetPropertyCountByOwnerAsync(Guid ownerId);
    Task<bool> IsPropertyAvailableAsync(Guid propertyId);
    Task UpdatePropertyRatingAsync(Guid propertyId);
    Task<IEnumerable<Property>> GetPropertiesWithBookingsAsync();
}
