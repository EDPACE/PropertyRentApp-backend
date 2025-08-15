using RentApp.Application.DTOs;
using RentApp.Application.Interfaces;
using RentApp.Domain.Entities;
using RentApp.Domain.Interfaces;
using RentApp.Domain.Enums;
using AutoMapper;

namespace RentApp.Application.Services;

public class ReferralService : IReferralService
{
    private readonly IReferralRepository _referralRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ReferralService(
        IReferralRepository referralRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _referralRepository = referralRepository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ReferralDto>> GetUserReferralsAsync(Guid userId)
    {
        var referrals = await _referralRepository.GetUserReferralsAsync(userId);

        var referralDtos = new List<ReferralDto>();
        foreach (var referral in referrals)
        {
            var referralDto = _mapper.Map<ReferralDto>(referral);
            referralDto.ReferredUserName = referral.ReferredUser.Name;
            referralDtos.Add(referralDto);
        }

        return referralDtos;
    }

    public async Task<decimal> GetUserEarningsAsync(Guid userId)
    {
        return await _referralRepository.GetTotalEarningsForUserAsync(userId);
    }

    public async Task<WithdrawalResultDto> WithdrawEarningsAsync(Guid userId, decimal amount)
    {
        // Validate user exists
        var user = await _userRepository.GetAsync(u => u.UserId == userId);
        if (user == null)
        {
            throw new ArgumentException("User not found.");
        }

        // Get total earnings
        var totalEarnings = await GetUserEarningsAsync(userId);
        
        if (amount > totalEarnings)
        {
            throw new ArgumentException("Withdrawal amount cannot exceed total earnings.");
        }

        if (amount <= 0)
        {
            throw new ArgumentException("Withdrawal amount must be greater than zero.");
        }

        // Create withdrawal record (you might want to create a separate Withdrawal entity)
        // For now, we'll just return the withdrawal result
        var withdrawalId = Guid.NewGuid();

        // Update referral earnings (reduce by withdrawal amount)
        var referrals = await _referralRepository.GetUserReferralsAsync(userId);
        var remainingAmount = amount;
        
        foreach (var referral in referrals.OrderBy(r => r.CreatedAt))
        {
            if (remainingAmount <= 0) break;
            
            var deductionAmount = Math.Min(referral.EarnedAmount, remainingAmount);
            referral.EarnedAmount -= deductionAmount;
            referral.UpdatedAt = DateTime.UtcNow;
            remainingAmount -= deductionAmount;
        }

        await _unitOfWork.SaveChangesAsync();

        return new WithdrawalResultDto
        {
            WithdrawalId = withdrawalId,
            Amount = amount
        };
    }
}
