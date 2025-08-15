using System.ComponentModel.DataAnnotations;
using RentApp.Domain.Enums;

namespace RentApp.Application.DTOs;

public class CreatePropertyDto
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(200)]
    public string StreetName { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(100)]
    public string City { get; set; } = string.Empty;
    
    [Required]
    public PropertyType PropertyType { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal Price { get; set; }
    
    [Required]
    [MaxLength(500)]
    public string CompleteAddress { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string? LocationLink { get; set; }
}
