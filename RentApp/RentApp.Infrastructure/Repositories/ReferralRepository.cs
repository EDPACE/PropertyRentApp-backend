using Microsoft.EntityFrameworkCore;
using RentApp.Domain.Entities;
using RentApp.Domain.Interfaces;
using RentApp.Domain.Enums;

namespace RentApp.Infrastructure.Repositories;

public class ReferralRepository : Repository<Referral>, IReferralRepository
{
    public ReferralRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Referral?> GetByIdWithDetailsAsync(Guid id)
    {
        return await _dbSet
            .Include(r => r.ReferrerUser)
            .Include(r => r.ReferredUser)
            .FirstOrDefaultAsync(r => r.ReferralId == id);
    }

    public async Task<IEnumerable<Referral>> GetUserReferralsAsync(Guid userId)
    {
        return await _dbSet
            .Where(r => r.ReferrerUserId == userId)
            .Include(r => r.ReferredUser)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Referral>> GetReferralsByStatusAsync(ReferralStatus status)
    {
        return await _dbSet
            .Where(r => r.Status == status)
            .Include(r => r.ReferrerUser)
            .Include(r => r.ReferredUser)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Referral>> GetReferralsByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _dbSet
            .Where(r => r.CreatedAt >= startDate && r.CreatedAt <= endDate)
            .Include(r => r.ReferrerUser)
            .Include(r => r.ReferredUser)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<decimal> GetTotalEarningsForUserAsync(Guid userId)
    {
        return await _dbSet
            .Where(r => r.ReferrerUserId == userId)
            .SumAsync(r => r.EarnedAmount);
    }

    public async Task<decimal> GetTotalEarningsByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _dbSet
            .Where(r => r.CreatedAt >= startDate && r.CreatedAt <= endDate)
            .SumAsync(r => r.EarnedAmount);
    }

    public async Task<IEnumerable<Referral>> GetSuccessfulReferralsAsync(Guid userId)
    {
        return await _dbSet
            .Where(r => r.ReferrerUserId == userId && r.Status == ReferralStatus.Enrolled)
            .Include(r => r.ReferredUser)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<int> GetReferralCountForUserAsync(Guid userId)
    {
        return await _dbSet
            .CountAsync(r => r.ReferrerUserId == userId);
    }

    public async Task<int> GetSuccessfulReferralCountForUserAsync(Guid userId)
    {
        return await _dbSet
            .CountAsync(r => r.ReferrerUserId == userId && r.Status == ReferralStatus.Enrolled);
    }

    public async Task<bool> HasUserBeenReferredAsync(Guid userId)
    {
        return await _dbSet
            .AnyAsync(r => r.ReferredUserId == userId);
    }

    public async Task<IEnumerable<Referral>> GetTopReferrersAsync(int count = 10)
    {
        return await _dbSet
            .GroupBy(r => r.ReferrerUserId)
            .Select(g => new
            {
                ReferrerUserId = g.Key,
                TotalEarnings = g.Sum(r => r.EarnedAmount),
                ReferralCount = g.Count()
            })
            .OrderByDescending(x => x.TotalEarnings)
            .Take(count)
            .Join(_dbSet, x => x.ReferrerUserId, r => r.ReferrerUserId, (x, r) => r)
            .Include(r => r.ReferrerUser)
            .ToListAsync();
    }
}
