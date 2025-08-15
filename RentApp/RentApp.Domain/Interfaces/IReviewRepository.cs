using RentApp.Domain.Entities;

namespace RentApp.Domain.Interfaces;

public interface IReviewRepository : IRepository<Review>
{
    Task<Review?> GetByIdWithDetailsAsync(Guid id);
    Task<IEnumerable<Review>> GetPropertyReviewsAsync(Guid propertyId);
    Task<IEnumerable<Review>> GetUserReviewsAsync(Guid userId);
    Task<IEnumerable<Review>> GetReviewsByRatingAsync(int rating);
    Task<IEnumerable<Review>> GetReviewsByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<decimal> GetAverageRatingForPropertyAsync(Guid propertyId);
    Task<int> GetReviewCountForPropertyAsync(Guid propertyId);
    Task<bool> HasUserReviewedPropertyAsync(Guid userId, Guid propertyId);
    Task<IEnumerable<Review>> GetRecentReviewsAsync(int count = 10);
    Task<IEnumerable<Review>> GetTopRatedReviewsAsync(int count = 10);
}
