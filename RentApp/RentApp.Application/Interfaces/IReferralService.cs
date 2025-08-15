using RentApp.Application.DTOs;

namespace RentApp.Application.Interfaces;

public interface IReferralService
{
    Task<IEnumerable<ReferralDto>> GetUserReferralsAsync(Guid userId);
    Task<decimal> GetUserEarningsAsync(Guid userId);
    Task<WithdrawalResultDto> WithdrawEarningsAsync(Guid userId, decimal amount);
}

public class ReferralDto
{
    public Guid ReferralId { get; set; }
    public string ReferredUserName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal EarnedAmount { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class WithdrawalResultDto
{
    public Guid WithdrawalId { get; set; }
    public decimal Amount { get; set; }
}
