using RentApp.Domain.Entities;
using RentApp.Domain.Enums;

namespace RentApp.Domain.Interfaces;

public interface IPaymentRepository : IRepository<Payment>
{
    Task<Payment?> GetByIdWithDetailsAsync(Guid id);
    Task<IEnumerable<Payment>> GetPaymentsByBookingAsync(Guid bookingId);
    Task<IEnumerable<Payment>> GetPaymentsByUserAsync(Guid userId);
    Task<IEnumerable<Payment>> GetPaymentsByStatusAsync(PaymentStatus status);
    Task<Payment?> GetByTransactionIdAsync(string transactionId);
    Task<IEnumerable<Payment>> GetPaymentsByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<decimal> GetTotalPaymentsAsync(DateTime? fromDate = null, DateTime? toDate = null, PaymentStatus? status = null);
    Task<IEnumerable<Payment>> GetPendingPaymentsAsync();
    Task<bool> HasSuccessfulPaymentAsync(Guid bookingId);
}
