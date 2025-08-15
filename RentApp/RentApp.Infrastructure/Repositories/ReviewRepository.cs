using Microsoft.EntityFrameworkCore;
using RentApp.Domain.Entities;
using RentApp.Domain.Interfaces;

namespace RentApp.Infrastructure.Repositories;

public class ReviewRepository : Repository<Review>, IReviewRepository
{
    public ReviewRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Review?> GetByIdWithDetailsAsync(Guid id)
    {
        return await _dbSet
            .Include(r => r.User)
            .Include(r => r.Property)
                .ThenInclude(p => p.Owner)
            .FirstOrDefaultAsync(r => r.ReviewId == id);
    }

    public async Task<IEnumerable<Review>> GetPropertyReviewsAsync(Guid propertyId)
    {
        return await _dbSet
            .Where(r => r.PropertyId == propertyId)
            .Include(r => r.User)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Review>> GetUserReviewsAsync(Guid userId)
    {
        return await _dbSet
            .Where(r => r.UserId == userId)
            .Include(r => r.Property)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Review>> GetReviewsByRatingAsync(int rating)
    {
        return await _dbSet
            .Where(r => r.Rating == rating)
            .Include(r => r.User)
            .Include(r => r.Property)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Review>> GetReviewsByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _dbSet
            .Where(r => r.CreatedAt >= startDate && r.CreatedAt <= endDate)
            .Include(r => r.User)
            .Include(r => r.Property)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<decimal> GetAverageRatingForPropertyAsync(Guid propertyId)
    {
        var averageRating = await _dbSet
            .Where(r => r.PropertyId == propertyId)
            .AverageAsync(r => r.Rating);
        
        return Math.Round(averageRating, 2);
    }

    public async Task<int> GetReviewCountForPropertyAsync(Guid propertyId)
    {
        return await _dbSet
            .CountAsync(r => r.PropertyId == propertyId);
    }

    public async Task<bool> HasUserReviewedPropertyAsync(Guid userId, Guid propertyId)
    {
        return await _dbSet
            .AnyAsync(r => r.UserId == userId && r.PropertyId == propertyId);
    }

    public async Task<IEnumerable<Review>> GetRecentReviewsAsync(int count = 10)
    {
        return await _dbSet
            .Include(r => r.User)
            .Include(r => r.Property)
            .OrderByDescending(r => r.CreatedAt)
            .Take(count)
            .ToListAsync();
    }

    public async Task<IEnumerable<Review>> GetTopRatedReviewsAsync(int count = 10)
    {
        return await _dbSet
            .Where(r => r.Rating >= 4)
            .Include(r => r.User)
            .Include(r => r.Property)
            .OrderByDescending(r => r.Rating)
            .ThenByDescending(r => r.CreatedAt)
            .Take(count)
            .ToListAsync();
    }
}
