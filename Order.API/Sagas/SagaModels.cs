namespace Order.API.Sagas;

public enum SagaStatus
{
    Started,
    InventoryReserved,
    DiscountApplied,
    PaymentProcessed,
    Completed,
    Compensating,
    Failed
}

public class OrderSagaState
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OrderId { get; set; }
    public SagaStatus Status { get; set; } = SagaStatus.Started;
    public bool InventoryReserved { get; set; }
    public bool DiscountApplied { get; set; }
    public bool PaymentProcessed { get; set; }
    public string? FailureReason { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}