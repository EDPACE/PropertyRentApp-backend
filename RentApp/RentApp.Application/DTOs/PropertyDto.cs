using RentApp.Domain.Enums;

namespace RentApp.Application.DTOs;

public class PropertyDto
{
    public Guid PropertyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string StreetName { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public PropertyType PropertyType { get; set; }
    public decimal Price { get; set; }
    public decimal Rating { get; set; }
    public string CompleteAddress { get; set; } = string.Empty;
    public string? LocationLink { get; set; }
    public Guid OwnerId { get; set; }
    public string OwnerName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public bool IsAvailable { get; set; }
}
