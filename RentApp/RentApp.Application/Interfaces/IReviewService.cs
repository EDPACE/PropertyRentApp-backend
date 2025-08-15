using RentApp.Application.DTOs;

namespace RentApp.Application.Interfaces;

public interface IReviewService
{
    Task<ReviewDto> CreateReviewAsync(CreateReviewDto createReviewDto, Guid userId);
    Task<IEnumerable<ReviewDto>> GetPropertyReviewsAsync(Guid propertyId);
}
