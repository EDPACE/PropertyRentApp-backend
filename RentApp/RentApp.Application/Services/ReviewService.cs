using RentApp.Application.DTOs;
using RentApp.Application.Interfaces;
using RentApp.Domain.Entities;
using RentApp.Domain.Interfaces;
using AutoMapper;

namespace RentApp.Application.Services;

public class ReviewService : IReviewService
{
    private readonly IReviewRepository _reviewRepository;
    private readonly IPropertyRepository _propertyRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ReviewService(
        IReviewRepository reviewRepository,
        IPropertyRepository propertyRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _reviewRepository = reviewRepository;
        _propertyRepository = propertyRepository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ReviewDto> CreateReviewAsync(CreateReviewDto createReviewDto, Guid userId)
    {
        // Validate property exists
        var property = await _propertyRepository.GetAsync(p => p.PropertyId == createReviewDto.PropertyId);
        if (property == null)
        {
            throw new ArgumentException("Property not found.");
        }

        // Validate user exists
        var user = await _userRepository.GetAsync(u => u.UserId == userId);
        if (user == null)
        {
            throw new ArgumentException("User not found.");
        }

        // Check if user has already reviewed this property
        var hasReviewed = await _reviewRepository.HasUserReviewedPropertyAsync(userId, createReviewDto.PropertyId);
        if (hasReviewed)
        {
            throw new ArgumentException("You have already reviewed this property.");
        }

        // Create review
        var review = new Review
        {
            ReviewId = Guid.NewGuid(),
            PropertyId = createReviewDto.PropertyId,
            UserId = userId,
            Rating = createReviewDto.Rating,
            Comment = createReviewDto.Comment,
            CreatedAt = DateTime.UtcNow
        };

        await _reviewRepository.AddAsync(review);

        // Update property rating
        await _propertyRepository.UpdatePropertyRatingAsync(property.PropertyId);

        await _unitOfWork.SaveChangesAsync();

        // Map to DTO
        var reviewDto = _mapper.Map<ReviewDto>(review);
        reviewDto.UserName = user.Name;
        reviewDto.PropertyName = property.Name;

        return reviewDto;
    }

    public async Task<IEnumerable<ReviewDto>> GetPropertyReviewsAsync(Guid propertyId)
    {
        var reviews = await _reviewRepository.GetPropertyReviewsAsync(propertyId);

        var reviewDtos = new List<ReviewDto>();
        foreach (var review in reviews)
        {
            var reviewDto = _mapper.Map<ReviewDto>(review);
            reviewDto.UserName = review.User.Name;
            reviewDto.PropertyName = review.Property.Name;
            reviewDtos.Add(reviewDto);
        }

        return reviewDtos;
    }
}
