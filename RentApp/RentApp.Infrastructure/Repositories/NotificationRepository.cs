using Microsoft.EntityFrameworkCore;
using RentApp.Domain.Entities;
using RentApp.Domain.Interfaces;
using RentApp.Domain.Enums;

namespace RentApp.Infrastructure.Repositories;

public class NotificationRepository : Repository<Notification>, INotificationRepository
{
    public NotificationRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Notification?> GetByIdWithDetailsAsync(Guid id)
    {
        return await _dbSet
            .Include(n => n.User)
            .FirstOrDefaultAsync(n => n.NotificationId == id);
    }

    public async Task<IEnumerable<Notification>> GetUserNotificationsAsync(Guid userId, bool? isRead = null)
    {
        var query = _dbSet.Where(n => n.UserId == userId);
        
        if (isRead.HasValue)
        {
            query = query.Where(n => n.IsRead == isRead.Value);
        }

        return await query
            .OrderByDescending(n => n.SentAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Notification>> GetNotificationsByTypeAsync(Guid userId, NotificationType type)
    {
        return await _dbSet
            .Where(n => n.UserId == userId && n.Type == type)
            .OrderByDescending(n => n.SentAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Notification>> GetNotificationsByDateRangeAsync(Guid userId, DateTime startDate, DateTime endDate)
    {
        return await _dbSet
            .Where(n => n.UserId == userId && n.SentAt >= startDate && n.SentAt <= endDate)
            .OrderByDescending(n => n.SentAt)
            .ToListAsync();
    }

    public async Task<int> GetUnreadCountAsync(Guid userId)
    {
        return await _dbSet
            .CountAsync(n => n.UserId == userId && !n.IsRead);
    }

    public async Task<int> GetNotificationCountByTypeAsync(Guid userId, NotificationType type)
    {
        return await _dbSet
            .CountAsync(n => n.UserId == userId && n.Type == type);
    }

    public async Task<IEnumerable<Notification>> GetRecentNotificationsAsync(Guid userId, int count = 10)
    {
        return await _dbSet
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.SentAt)
            .Take(count)
            .ToListAsync();
    }

    public async Task<IEnumerable<Notification>> GetUrgentNotificationsAsync(Guid userId)
    {
        return await _dbSet
            .Where(n => n.UserId == userId && 
                       (n.Type == NotificationType.PaymentReminder || n.Type == NotificationType.BookingUpdate))
            .OrderByDescending(n => n.SentAt)
            .ToListAsync();
    }

    public async Task MarkAllAsReadAsync(Guid userId)
    {
        var notifications = await _dbSet
            .Where(n => n.UserId == userId && !n.IsRead)
            .ToListAsync();

        foreach (var notification in notifications)
        {
            notification.IsRead = true;
            notification.ReadAt = DateTime.UtcNow;
            notification.UpdatedAt = DateTime.UtcNow;
        }
    }

    public async Task DeleteOldNotificationsAsync(Guid userId, int daysOld = 90)
    {
        var cutoffDate = DateTime.UtcNow.AddDays(-daysOld);
        var oldNotifications = await _dbSet
            .Where(n => n.UserId == userId && n.SentAt < cutoffDate)
            .ToListAsync();

        _dbSet.RemoveRange(oldNotifications);
    }

    public async Task<IEnumerable<Notification>> GetNotificationsForPropertyAsync(Guid propertyId, NotificationType type)
    {
        // This would typically involve a more complex query to find users related to a property
        // For now, we'll return an empty list as this would require additional business logic
        return new List<Notification>();
    }

    public async Task<IEnumerable<Notification>> GetBulkNotificationsAsync(IEnumerable<Guid> userIds, string title, string message, NotificationType type)
    {
        var notifications = userIds.Select(userId => new Notification
        {
            NotificationId = Guid.NewGuid(),
            UserId = userId,
            Title = title,
            Message = message,
            Type = type,
            IsRead = false,
            SentAt = DateTime.UtcNow
        }).ToList();

        await _dbSet.AddRangeAsync(notifications);
        return notifications;
    }
}
