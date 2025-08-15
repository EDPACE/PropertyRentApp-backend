using RentApp.Domain.Entities;

namespace RentApp.Domain.DomainEvents;

public class PropertyCreatedEvent : IDomainEvent
{
    public Property Property { get; }
    public DateTime OccurredOn { get; }

    public PropertyCreatedEvent(Property property)
    {
        Property = property;
        OccurredOn = DateTime.UtcNow;
    }
}
