using RentApp.Domain.Enums;

namespace RentApp.Application.DTOs;

public class BookingDto
{
    public Guid BookingId { get; set; }
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public Guid PropertyId { get; set; }
    public string PropertyName { get; set; } = string.Empty;
    public DateTime JoiningDate { get; set; }
    public int NoOfPeople { get; set; }
    public LockInPeriod LockInPeriod { get; set; }
    public decimal SecurityDepositAmount { get; set; }
    public decimal RentAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public BookingStatus BookingStatus { get; set; }
    public DateTime CreatedAt { get; set; }
}
