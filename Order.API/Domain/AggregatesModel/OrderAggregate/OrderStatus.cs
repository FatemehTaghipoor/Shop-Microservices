namespace Order.API.Domain.AggregatesModel.OrderAggregate;

public enum OrderStatus
{
    Pending,
    InventoryReserved,
    DiscountApplied,
    PaymentProcessed,
    Completed,
    Cancelled
}