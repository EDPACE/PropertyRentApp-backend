using RentApp.Domain.Entities;
using RentApp.Domain.Enums;

namespace RentApp.Domain.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByMobileNumberAsync(string mobileNumber);
    Task<User?> GetByEmailAsync(string email);
    Task<IEnumerable<User>> GetUsersByTypeAsync(UserType userType);
    Task<IEnumerable<User>> GetActiveUsersAsync();
    Task<bool> IsMobileNumberUniqueAsync(string mobileNumber, Guid? excludeUserId = null);
    Task<bool> IsEmailUniqueAsync(string email, Guid? excludeUserId = null);
}
