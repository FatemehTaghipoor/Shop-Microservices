using Order.API.Domain.Exceptions;
using Order.API.Domain.SeedWork;

namespace Order.API.Domain.AggregatesModel.OrderAggregate;

public class Order : AggregateRoot
{
    public string BuyerId { get; private set; }
    public OrderStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public decimal TotalAmount { get; private set; }
    public string? FailureReason { get; private set; }

    private readonly List<OrderItem> _items = new();
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    protected Order() { }

    public Order(string buyerId, IEnumerable<OrderItem> items)
    {
        BuyerId = buyerId;
        _items.AddRange(items);
        Status = OrderStatus.Pending;
        CreatedAt = DateTime.UtcNow;
        TotalAmount = _items.Sum(i => i.Total);
    }

    public void MarkInventoryReserved() => Status = OrderStatus.InventoryReserved;
    public void MarkDiscountApplied() => Status = OrderStatus.DiscountApplied;
    public void MarkPaymentProcessed() => Status = OrderStatus.PaymentProcessed;
    public void MarkCompleted() => Status = OrderStatus.Completed;

    public void Cancel(string reason)
    {
        Status = OrderStatus.Cancelled;
        FailureReason = reason;
    }

    public void ApplyDiscount(decimal discountAmount)
    {
        if (discountAmount < 0 || discountAmount > TotalAmount)
            throw new OrderDomainException("Invalid discount amount");
        TotalAmount -= discountAmount;
    }
}