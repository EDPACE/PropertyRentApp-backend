using Microsoft.EntityFrameworkCore;
using RentApp.Domain.Entities;
using RentApp.Domain.Interfaces;
using RentApp.Domain.Enums;

namespace RentApp.Infrastructure.Repositories;

public class PropertyRepository : Repository<Property>, IPropertyRepository
{
    public PropertyRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Property?> GetByIdWithDetailsAsync(Guid id)
    {
        return await _dbSet
            .Include(p => p.Owner)
            .Include(p => p.Bookings)
            .Include(p => p.Reviews)
            .FirstOrDefaultAsync(p => p.PropertyId == id);
    }

    public async Task<IEnumerable<Property>> GetPropertiesByOwnerAsync(Guid ownerId)
    {
        return await _dbSet
            .Where(p => p.OwnerId == ownerId)
            .Include(p => p.Owner)
            .Include(p => p.Bookings)
            .Include(p => p.Reviews)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Property>> GetAvailablePropertiesAsync()
    {
        return await _dbSet
            .Where(p => p.IsAvailable)
            .Include(p => p.Owner)
            .Include(p => p.Reviews)
            .OrderByDescending(p => p.Rating)
            .ThenByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Property>> GetPropertiesByTypeAsync(PropertyType propertyType)
    {
        return await _dbSet
            .Where(p => p.PropertyType == propertyType && p.IsAvailable)
            .Include(p => p.Owner)
            .Include(p => p.Reviews)
            .OrderByDescending(p => p.Rating)
            .ToListAsync();
    }

    public async Task<IEnumerable<Property>> GetPropertiesByPriceRangeAsync(decimal minPrice, decimal maxPrice)
    {
        return await _dbSet
            .Where(p => p.Price >= minPrice && p.Price <= maxPrice && p.IsAvailable)
            .Include(p => p.Owner)
            .Include(p => p.Reviews)
            .OrderBy(p => p.Price)
            .ToListAsync();
    }

    public async Task<IEnumerable<Property>> GetPropertiesByLocationAsync(string city, string? street = null)
    {
        var query = _dbSet.Where(p => p.City.Contains(city) && p.IsAvailable);
        
        if (!string.IsNullOrEmpty(street))
        {
            query = query.Where(p => p.StreetName.Contains(street));
        }

        return await query
            .Include(p => p.Owner)
            .Include(p => p.Reviews)
            .OrderByDescending(p => p.Rating)
            .ToListAsync();
    }

    public async Task<IEnumerable<Property>> GetTopRatedPropertiesAsync(int count = 10)
    {
        return await _dbSet
            .Where(p => p.IsAvailable && p.Rating > 0)
            .Include(p => p.Owner)
            .Include(p => p.Reviews)
            .OrderByDescending(p => p.Rating)
            .ThenByDescending(p => p.CreatedAt)
            .Take(count)
            .ToListAsync();
    }

    public async Task<IEnumerable<Property>> GetRecentlyAddedPropertiesAsync(int count = 10)
    {
        return await _dbSet
            .Where(p => p.IsAvailable)
            .Include(p => p.Owner)
            .Include(p => p.Reviews)
            .OrderByDescending(p => p.CreatedAt)
            .Take(count)
            .ToListAsync();
    }

    public async Task<IEnumerable<Property>> SearchPropertiesAsync(string searchTerm)
    {
        return await _dbSet
            .Where(p => p.IsAvailable && 
                       (p.Name.Contains(searchTerm) || 
                        p.StreetName.Contains(searchTerm) || 
                        p.City.Contains(searchTerm) ||
                        p.CompleteAddress.Contains(searchTerm)))
            .Include(p => p.Owner)
            .Include(p => p.Reviews)
            .OrderByDescending(p => p.Rating)
            .ToListAsync();
    }

    public async Task<decimal> GetAveragePriceByTypeAsync(PropertyType propertyType)
    {
        var averagePrice = await _dbSet
            .Where(p => p.PropertyType == propertyType && p.IsAvailable)
            .AverageAsync(p => p.Price);
        
        return Math.Round(averagePrice, 2);
    }

    public async Task<int> GetPropertyCountByOwnerAsync(Guid ownerId)
    {
        return await _dbSet
            .CountAsync(p => p.OwnerId == ownerId);
    }

    public async Task<bool> IsPropertyAvailableAsync(Guid propertyId)
    {
        var property = await _dbSet
            .FirstOrDefaultAsync(p => p.PropertyId == propertyId);
        
        return property?.IsAvailable ?? false;
    }

    public async Task UpdatePropertyRatingAsync(Guid propertyId)
    {
        var property = await _dbSet
            .Include(p => p.Reviews)
            .FirstOrDefaultAsync(p => p.PropertyId == propertyId);
        
        if (property?.Reviews != null && property.Reviews.Any())
        {
            property.Rating = Math.Round(property.Reviews.Average(r => r.Rating), 2);
            property.UpdatedAt = DateTime.UtcNow;
        }
    }

    public async Task<IEnumerable<Property>> GetPropertiesWithBookingsAsync()
    {
        return await _dbSet
            .Where(p => p.Bookings.Any())
            .Include(p => p.Owner)
            .Include(p => p.Bookings)
            .Include(p => p.Reviews)
            .OrderByDescending(p => p.Bookings.Count)
            .ToListAsync();
    }
}
