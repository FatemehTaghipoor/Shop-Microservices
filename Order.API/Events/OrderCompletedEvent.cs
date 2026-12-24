namespace Order.API.Events;

public record OrderCompletedEvent(Guid OrderId, string BuyerId, decimal TotalAmount, DateTime CompletedAt);