namespace Order.API.Events;

public record OrderFailedEvent(Guid OrderId, string Reason, DateTime FailedAt);