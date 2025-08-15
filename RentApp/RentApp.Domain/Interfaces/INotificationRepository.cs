using RentApp.Domain.Entities;
using RentApp.Domain.Enums;

namespace RentApp.Domain.Interfaces;

public interface INotificationRepository : IRepository<Notification>
{
    Task<Notification?> GetByIdWithDetailsAsync(Guid id);
    Task<IEnumerable<Notification>> GetUserNotificationsAsync(Guid userId, bool? isRead = null);
    Task<IEnumerable<Notification>> GetNotificationsByTypeAsync(Guid userId, NotificationType type);
    Task<IEnumerable<Notification>> GetNotificationsByDateRangeAsync(Guid userId, DateTime startDate, DateTime endDate);
    Task<int> GetUnreadCountAsync(Guid userId);
    Task<int> GetNotificationCountByTypeAsync(Guid userId, NotificationType type);
    Task<IEnumerable<Notification>> GetRecentNotificationsAsync(Guid userId, int count = 10);
    Task<IEnumerable<Notification>> GetUrgentNotificationsAsync(Guid userId);
    Task MarkAllAsReadAsync(Guid userId);
    Task DeleteOldNotificationsAsync(Guid userId, int daysOld = 90);
    Task<IEnumerable<Notification>> GetNotificationsForPropertyAsync(Guid propertyId, NotificationType type);
    Task<IEnumerable<Notification>> GetBulkNotificationsAsync(IEnumerable<Guid> userIds, string title, string message, NotificationType type);
}
