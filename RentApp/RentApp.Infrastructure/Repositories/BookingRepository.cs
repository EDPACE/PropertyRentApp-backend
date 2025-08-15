using Microsoft.EntityFrameworkCore;
using RentApp.Domain.Entities;
using RentApp.Domain.Interfaces;
using RentApp.Domain.Enums;

namespace RentApp.Infrastructure.Repositories;

public class BookingRepository : Repository<Booking>, IBookingRepository
{
    public BookingRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Booking?> GetByIdWithDetailsAsync(Guid id)
    {
        return await _dbSet
            .Include(b => b.User)
            .Include(b => b.Property)
                .ThenInclude(p => p.Owner)
            .Include(b => b.Payments)
            .FirstOrDefaultAsync(b => b.BookingId == id);
    }

    public async Task<IEnumerable<Booking>> GetUserBookingsAsync(Guid userId)
    {
        return await _dbSet
            .Where(b => b.UserId == userId)
            .Include(b => b.Property)
            .Include(b => b.Payments)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Booking>> GetPropertyBookingsAsync(Guid propertyId)
    {
        return await _dbSet
            .Where(b => b.PropertyId == propertyId)
            .Include(b => b.User)
            .Include(b => b.Payments)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Booking>> GetBookingsByStatusAsync(BookingStatus status)
    {
        return await _dbSet
            .Where(b => b.BookingStatus == status)
            .Include(b => b.User)
            .Include(b => b.Property)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Booking>> GetBookingsByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _dbSet
            .Where(b => b.JoiningDate >= startDate && b.JoiningDate <= endDate)
            .Include(b => b.User)
            .Include(b => b.Property)
            .OrderBy(b => b.JoiningDate)
            .ToListAsync();
    }

    public async Task<bool> IsPropertyAvailableForDateRangeAsync(Guid propertyId, DateTime startDate, DateTime endDate, Guid? excludeBookingId = null)
    {
        var query = _dbSet.Where(b => b.PropertyId == propertyId && 
                                     b.BookingStatus != BookingStatus.Cancelled &&
                                     ((b.JoiningDate <= startDate && b.JoiningDate.AddDays(GetLockInPeriodDays(b.LockInPeriod)) > startDate) ||
                                      (b.JoiningDate < endDate && b.JoiningDate.AddDays(GetLockInPeriodDays(b.LockInPeriod)) >= endDate) ||
                                      (b.JoiningDate >= startDate && b.JoiningDate < endDate)));

        if (excludeBookingId.HasValue)
        {
            query = query.Where(b => b.BookingId != excludeBookingId.Value);
        }

        return !await query.AnyAsync();
    }

    public async Task<IEnumerable<Booking>> GetUpcomingBookingsAsync(int daysAhead = 30)
    {
        var targetDate = DateTime.UtcNow.AddDays(daysAhead);
        return await _dbSet
            .Where(b => b.JoiningDate <= targetDate && b.BookingStatus == BookingStatus.Confirmed)
            .Include(b => b.User)
            .Include(b => b.Property)
            .OrderBy(b => b.JoiningDate)
            .ToListAsync();
    }

    public async Task<decimal> GetTotalRevenueAsync(DateTime? fromDate = null, DateTime? toDate = null)
    {
        var query = _dbSet.Where(b => b.BookingStatus == BookingStatus.Confirmed);
        
        if (fromDate.HasValue)
            query = query.Where(b => b.CreatedAt >= fromDate.Value);
        
        if (toDate.HasValue)
            query = query.Where(b => b.CreatedAt <= toDate.Value);

        return await query.SumAsync(b => b.TotalAmount);
    }

    private int GetLockInPeriodDays(LockInPeriod lockInPeriod)
    {
        return lockInPeriod switch
        {
            LockInPeriod.SixMonths => 180,
            LockInPeriod.OneYear => 365,
            _ => 0
        };
    }
}
