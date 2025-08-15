using System.ComponentModel.DataAnnotations;

namespace RentApp.Domain.Entities;

public class Review
{
    public Guid ReviewId { get; set; }
    
    public Guid PropertyId { get; set; }
    public virtual Property Property { get; set; } = null!;
    
    public Guid UserId { get; set; }
    public virtual User User { get; set; } = null!;
    
    [Range(1, 5)]
    public int Rating { get; set; }
    
    [MaxLength(1000)]
    public string? Comment { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
