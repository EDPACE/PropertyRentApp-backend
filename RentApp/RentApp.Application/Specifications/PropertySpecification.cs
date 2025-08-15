using RentApp.Domain.Entities;
using RentApp.Domain.Enums;

namespace RentApp.Application.Specifications;

public class PropertySpecification
{
    public string? City { get; set; }
    public PropertyType? PropertyType { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public decimal? MinRating { get; set; }
    public bool? IsAvailable { get; set; }

    public IQueryable<Property> Apply(IQueryable<Property> query)
    {
        if (!string.IsNullOrWhiteSpace(City))
            query = query.Where(p => p.City.ToLower().Contains(City.ToLower()));
        
        if (PropertyType.HasValue)
            query = query.Where(p => p.PropertyType == PropertyType.Value);
        
        if (MinPrice.HasValue)
            query = query.Where(p => p.Price >= MinPrice.Value);
        
        if (MaxPrice.HasValue)
            query = query.Where(p => p.Price <= MaxPrice.Value);
        
        if (MinRating.HasValue)
            query = query.Where(p => p.Rating >= MinRating.Value);
        
        if (IsAvailable.HasValue)
            query = query.Where(p => p.IsAvailable == IsAvailable.Value);
        
        return query;
    }
}
