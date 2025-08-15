using Microsoft.EntityFrameworkCore;
using RentApp.Domain.Entities;
using RentApp.Domain.Interfaces;

namespace RentApp.Infrastructure.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<User?> GetByMobileNumberAsync(string mobileNumber)
    {
        return await _dbSet
            .Include(u => u.Properties)
            .Include(u => u.Bookings)
            .Include(u => u.Reviews)
            .Include(u => u.Referrals)
            .Include(u => u.Notifications)
            .FirstOrDefaultAsync(u => u.MobileNumber == mobileNumber);
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _dbSet
            .Include(u => u.Properties)
            .Include(u => u.Bookings)
            .Include(u => u.Reviews)
            .Include(u => u.Referrals)
            .Include(u => u.Notifications)
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<IEnumerable<User>> GetUsersByTypeAsync(Domain.Enums.UserType userType)
    {
        return await _dbSet
            .Where(u => u.UserType == userType)
            .Include(u => u.Properties)
            .ToListAsync();
    }

    public async Task<IEnumerable<User>> GetActiveUsersAsync()
    {
        return await _dbSet
            .Where(u => u.IsActive)
            .Include(u => u.Properties)
            .ToListAsync();
    }

    public async Task<bool> IsMobileNumberUniqueAsync(string mobileNumber, Guid? excludeUserId = null)
    {
        var query = _dbSet.Where(u => u.MobileNumber == mobileNumber);
        
        if (excludeUserId.HasValue)
        {
            query = query.Where(u => u.UserId != excludeUserId.Value);
        }

        return !await query.AnyAsync();
    }

    public async Task<bool> IsEmailUniqueAsync(string email, Guid? excludeUserId = null)
    {
        var query = _dbSet.Where(u => u.Email == email);
        
        if (excludeUserId.HasValue)
        {
            query = query.Where(u => u.UserId != excludeUserId.Value);
        }

        return !await query.AnyAsync();
    }
}
