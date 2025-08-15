using System.ComponentModel.DataAnnotations;

namespace RentApp.Application.DTOs;

public class CreateReviewDto
{
    [Required]
    public Guid PropertyId { get; set; }
    
    [Required]
    [Range(1, 5)]
    public int Rating { get; set; }
    
    [MaxLength(1000)]
    public string? Comment { get; set; }
}
