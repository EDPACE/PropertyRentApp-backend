using RentApp.Application.DTOs;
using RentApp.Application.Interfaces;
using RentApp.Domain.Entities;
using RentApp.Domain.Interfaces;
using RentApp.Domain.Enums;
using AutoMapper;

namespace RentApp.Application.Services;

public class BookingService : IBookingService
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IPropertyRepository _propertyRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public BookingService(
        IBookingRepository bookingRepository,
        IPropertyRepository propertyRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _bookingRepository = bookingRepository;
        _propertyRepository = propertyRepository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<BookingDto> CreateBookingAsync(CreateBookingDto createBookingDto, Guid userId)
    {
        // Validate property exists and is available
        var property = await _propertyRepository.GetAsync(p => p.PropertyId == createBookingDto.PropertyId);
        if (property == null)
        {
            throw new ArgumentException("Property not found.");
        }

        if (!property.IsAvailable)
        {
            throw new ArgumentException("Property is not available for booking.");
        }

        // Validate user exists
        var user = await _userRepository.GetAsync(u => u.UserId == userId);
        if (user == null)
        {
            throw new ArgumentException("User not found.");
        }

        // Calculate total amount
        var totalAmount = createBookingDto.SecurityDepositAmount + createBookingDto.RentAmount;

        // Create booking
        var booking = new Booking
        {
            BookingId = Guid.NewGuid(),
            UserId = userId,
            PropertyId = createBookingDto.PropertyId,
            JoiningDate = createBookingDto.JoiningDate,
            NoOfPeople = createBookingDto.NoOfPeople,
            LockInPeriod = createBookingDto.LockInPeriod,
            SecurityDepositAmount = createBookingDto.SecurityDepositAmount,
            RentAmount = createBookingDto.RentAmount,
            TotalAmount = totalAmount,
            BookingStatus = BookingStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        await _bookingRepository.AddAsync(booking);
        await _unitOfWork.SaveChangesAsync();

        // Map to DTO
        var bookingDto = _mapper.Map<BookingDto>(booking);
        bookingDto.UserName = user.Name;
        bookingDto.PropertyName = property.Name;

        return bookingDto;
    }

    public async Task<BookingDto?> GetBookingByIdAsync(Guid id, Guid userId)
    {
        var booking = await _bookingRepository.GetByIdWithDetailsAsync(id);
        
        if (booking == null || booking.UserId != userId)
        {
            return null;
        }

        var bookingDto = _mapper.Map<BookingDto>(booking);
        bookingDto.UserName = booking.User.Name;
        bookingDto.PropertyName = booking.Property.Name;

        return bookingDto;
    }

    public async Task<IEnumerable<BookingDto>> GetUserBookingsAsync(Guid userId)
    {
        var bookings = await _bookingRepository.GetUserBookingsAsync(userId);

        var bookingDtos = new List<BookingDto>();
        foreach (var booking in bookings)
        {
            var bookingDto = _mapper.Map<BookingDto>(booking);
            bookingDto.UserName = booking.User.Name;
            bookingDto.PropertyName = booking.Property.Name;
            bookingDtos.Add(bookingDto);
        }

        return bookingDtos;
    }
}
