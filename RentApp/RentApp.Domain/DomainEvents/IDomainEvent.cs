namespace RentApp.Domain.DomainEvents;

public interface IDomainEvent
{
    DateTime OccurredOn { get; }
}
