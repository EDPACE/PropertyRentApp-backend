using RentApp.Application.DTOs;

namespace RentApp.Application.Interfaces;

public interface IBookingService
{
    Task<BookingDto> CreateBookingAsync(CreateBookingDto createBookingDto, Guid userId);
    Task<BookingDto?> GetBookingByIdAsync(Guid id, Guid userId);
    Task<IEnumerable<BookingDto>> GetUserBookingsAsync(Guid userId);
}
