using Microsoft.EntityFrameworkCore;
using RentApp.Domain.Entities;
using RentApp.Domain.Interfaces;
using RentApp.Domain.Enums;

namespace RentApp.Infrastructure.Repositories;

public class PaymentRepository : Repository<Payment>, IPaymentRepository
{
    public PaymentRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Payment?> GetByIdWithDetailsAsync(Guid id)
    {
        return await _dbSet
            .Include(p => p.Booking)
                .ThenInclude(b => b.User)
            .Include(p => p.Booking)
                .ThenInclude(b => b.Property)
            .FirstOrDefaultAsync(p => p.PaymentId == id);
    }

    public async Task<IEnumerable<Payment>> GetPaymentsByBookingAsync(Guid bookingId)
    {
        return await _dbSet
            .Where(p => p.BookingId == bookingId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Payment>> GetPaymentsByUserAsync(Guid userId)
    {
        return await _dbSet
            .Where(p => p.Booking.UserId == userId)
            .Include(p => p.Booking)
                .ThenInclude(b => b.Property)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Payment>> GetPaymentsByStatusAsync(PaymentStatus status)
    {
        return await _dbSet
            .Where(p => p.PaymentStatus == status)
            .Include(p => p.Booking)
                .ThenInclude(b => b.User)
            .Include(p => p.Booking)
                .ThenInclude(b => b.Property)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<Payment?> GetByTransactionIdAsync(string transactionId)
    {
        return await _dbSet
            .Include(p => p.Booking)
            .FirstOrDefaultAsync(p => p.TransactionId == transactionId);
    }

    public async Task<IEnumerable<Payment>> GetPaymentsByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _dbSet
            .Where(p => p.Date >= startDate && p.Date <= endDate)
            .Include(p => p.Booking)
                .ThenInclude(b => b.User)
            .Include(p => p.Booking)
                .ThenInclude(b => b.Property)
            .OrderByDescending(p => p.Date)
            .ToListAsync();
    }

    public async Task<decimal> GetTotalPaymentsAsync(DateTime? fromDate = null, DateTime? toDate = null, PaymentStatus? status = null)
    {
        var query = _dbSet.AsQueryable();
        
        if (fromDate.HasValue)
            query = query.Where(p => p.Date >= fromDate.Value);
        
        if (toDate.HasValue)
            query = query.Where(p => p.Date <= toDate.Value);
        
        if (status.HasValue)
            query = query.Where(p => p.PaymentStatus == status.Value);

        return await query.SumAsync(p => p.Amount);
    }

    public async Task<IEnumerable<Payment>> GetPendingPaymentsAsync()
    {
        return await _dbSet
            .Where(p => p.PaymentStatus == PaymentStatus.Pending)
            .Include(p => p.Booking)
                .ThenInclude(b => b.User)
            .Include(p => p.Booking)
                .ThenInclude(b => b.Property)
            .OrderBy(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> HasSuccessfulPaymentAsync(Guid bookingId)
    {
        return await _dbSet
            .AnyAsync(p => p.BookingId == bookingId && p.PaymentStatus == PaymentStatus.Paid);
    }
}
