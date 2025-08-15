using RentApp.Domain.Entities;
using RentApp.Domain.Enums;

namespace RentApp.Domain.Interfaces;

public interface IReferralRepository : IRepository<Referral>
{
    Task<Referral?> GetByIdWithDetailsAsync(Guid id);
    Task<IEnumerable<Referral>> GetUserReferralsAsync(Guid userId);
    Task<IEnumerable<Referral>> GetReferralsByStatusAsync(ReferralStatus status);
    Task<IEnumerable<Referral>> GetReferralsByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<decimal> GetTotalEarningsForUserAsync(Guid userId);
    Task<decimal> GetTotalEarningsByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<IEnumerable<Referral>> GetSuccessfulReferralsAsync(Guid userId);
    Task<int> GetReferralCountForUserAsync(Guid userId);
    Task<int> GetSuccessfulReferralCountForUserAsync(Guid userId);
    Task<bool> HasUserBeenReferredAsync(Guid userId);
    Task<IEnumerable<Referral>> GetTopReferrersAsync(int count = 10);
}
