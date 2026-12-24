namespace Shared.Events;

public record OrderCreatedEvent(Guid OrderId, string BuyerId, decimal TotalAmount, DateTime CreatedAt);