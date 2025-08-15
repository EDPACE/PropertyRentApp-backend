using System.ComponentModel.DataAnnotations;
using RentApp.Domain.Enums;

namespace RentApp.Application.DTOs;

public class CreateBookingDto
{
    [Required]
    public Guid PropertyId { get; set; }
    
    [Required]
    public DateTime JoiningDate { get; set; }
    
    [Range(1, 10)]
    public int NoOfPeople { get; set; }
    
    [Required]
    public LockInPeriod LockInPeriod { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal SecurityDepositAmount { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal RentAmount { get; set; }
}
