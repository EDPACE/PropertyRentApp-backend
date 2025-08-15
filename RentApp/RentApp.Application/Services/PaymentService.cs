using RentApp.Application.DTOs;
using RentApp.Application.Interfaces;
using RentApp.Domain.Entities;
using RentApp.Domain.Interfaces;
using RentApp.Domain.Enums;
using RentApp.Infrastructure.ExternalServices;

namespace RentApp.Application.Services;

public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IBookingRepository _bookingRepository;
    private readonly IUserRepository _userRepository;
    private readonly IPaymentGatewayService _paymentGatewayService;
    private readonly IUnitOfWork _unitOfWork;

    public PaymentService(
        IPaymentRepository paymentRepository,
        IBookingRepository bookingRepository,
        IUserRepository userRepository,
        IPaymentGatewayService paymentGatewayService,
        IUnitOfWork unitOfWork)
    {
        _paymentRepository = paymentRepository;
        _bookingRepository = bookingRepository;
        _userRepository = userRepository;
        _paymentGatewayService = paymentGatewayService;
        _unitOfWork = unitOfWork;
    }

    public async Task<PaymentInitiationResultDto> InitiatePaymentAsync(Guid bookingId, decimal amount, Guid userId)
    {
        // Validate booking exists and belongs to user
        var booking = await _bookingRepository.GetAsync(b => b.BookingId == bookingId && b.UserId == userId);
        if (booking == null)
        {
            throw new ArgumentException("Booking not found or does not belong to user.");
        }

        // Validate user exists
        var user = await _userRepository.GetAsync(u => u.UserId == userId);
        if (user == null)
        {
            throw new ArgumentException("User not found.");
        }

        // Validate amount matches booking total
        if (amount != booking.TotalAmount)
        {
            throw new ArgumentException("Payment amount does not match booking total amount.");
        }

        // Initiate payment with payment gateway
        var paymentResult = await _paymentGatewayService.InitiatePaymentAsync(
            amount, 
            "INR", 
            $"Payment for booking {booking.BookingId}");

        if (!paymentResult.Success)
        {
            throw new InvalidOperationException($"Payment initiation failed: {paymentResult.ErrorMessage}");
        }

        // Create payment record
        var payment = new Payment
        {
            PaymentId = Guid.NewGuid(),
            BookingId = bookingId,
            Amount = amount,
            Date = DateTime.UtcNow,
            TransactionId = paymentResult.TransactionId,
            PaymentStatus = PaymentStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        await _paymentRepository.AddAsync(payment);
        await _unitOfWork.SaveChangesAsync();

        return new PaymentInitiationResultDto
        {
            PaymentId = payment.PaymentId,
            TransactionId = payment.TransactionId,
            PaymentUrl = paymentResult.PaymentUrl
        };
    }

    public async Task<PaymentConfirmationResultDto> ConfirmPaymentAsync(Guid paymentId, string transactionId, Guid userId)
    {
        // Validate payment exists and belongs to user's booking
        var payment = await _paymentRepository.GetByIdWithDetailsAsync(paymentId);

        if (payment == null)
        {
            throw new ArgumentException("Payment not found.");
        }

        if (payment.Booking.UserId != userId)
        {
            throw new ArgumentException("Payment does not belong to user.");
        }

        // Check payment status with payment gateway
        var statusResult = await _paymentGatewayService.CheckPaymentStatusAsync(transactionId);
        
        if (!statusResult.Success)
        {
            throw new InvalidOperationException($"Failed to check payment status: {statusResult.ErrorMessage}");
        }

        // Update payment status
        payment.PaymentStatus = statusResult.Status switch
        {
            "success" or "completed" => PaymentStatus.Paid,
            "failed" or "cancelled" => PaymentStatus.Failed,
            _ => PaymentStatus.Pending
        };

        payment.UpdatedAt = DateTime.UtcNow;

        // If payment is successful, update booking status
        if (payment.PaymentStatus == PaymentStatus.Paid)
        {
            payment.Booking.BookingStatus = BookingStatus.Confirmed;
            payment.Booking.UpdatedAt = DateTime.UtcNow;
        }

        await _unitOfWork.SaveChangesAsync();

        return new PaymentConfirmationResultDto
        {
            PaymentStatus = payment.PaymentStatus.ToString()
        };
    }
}
