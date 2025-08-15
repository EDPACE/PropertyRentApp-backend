using System.ComponentModel.DataAnnotations;
using RentApp.Domain.Enums;

namespace RentApp.Domain.Entities;

public class Property
{
    public Guid PropertyId { get; set; }
    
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
    
    [Range(0, 5)]
    public decimal Rating { get; set; }
    
    [Required]
    [MaxLength(500)]
    public string CompleteAddress { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string? LocationLink { get; set; }
    
    public Guid OwnerId { get; set; }
    public virtual User Owner { get; set; } = null!;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsAvailable { get; set; } = true;

    // Navigation properties
    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
}
