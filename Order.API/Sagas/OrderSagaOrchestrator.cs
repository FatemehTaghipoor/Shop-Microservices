using Order.API.Application.Contracts;
using Order.API.Events;
using Order.API.Infrastructure.Outbox;
using Order.API.Infrastructure.Persistence;
using Shared.Events;
using OrderEntity = Order.API.Domain.AggregatesModel.OrderAggregate.Order;

namespace Order.API.Sagas;

public class OrderSagaOrchestrator
{
    private readonly IInventoryService _inventory;
    private readonly IDiscountService _discount;
    private readonly IPaymentService _payment;
    private readonly IOutboxWriter _outbox;
    private readonly OrderContext _db;
    private readonly ILogger<OrderSagaOrchestrator> _logger;

    public OrderSagaOrchestrator(
        IInventoryService inventory,
        IDiscountService discount,
        IPaymentService payment,
        IOutboxWriter outbox,
        OrderContext db,
        ILogger<OrderSagaOrchestrator> logger)
    {
        _inventory = inventory;
        _discount = discount;
        _payment = payment;
        _outbox = outbox;
        _db = db;
        _logger = logger;
    }

    public async Task<OrderSagaState> ExecuteAsync(OrderEntity order, CancellationToken ct = default)
    {
        var saga = new OrderSagaState { OrderId = order.Id };
        _db.SagaStates.Add(saga);
        await _db.SaveChangesAsync(ct);

        try
        {
            // Step 1: Reserve inventory
            foreach (var item in order.Items)
            {
                if (!await _inventory.ReserveAsync(order.Id, item.ProductId, item.Quantity, ct))
                    throw new InvalidOperationException($"Inventory reservation failed for product {item.ProductId}");
            }
            saga.InventoryReserved = true;
            saga.Status = SagaStatus.InventoryReserved;
            order.MarkInventoryReserved();
            await _db.SaveChangesAsync(ct);

            // Step 2: Apply discount
            decimal totalDiscount = 0;
            foreach (var item in order.Items)
                totalDiscount += await _discount.GetDiscountAsync(item.ProductId, ct);

            if (totalDiscount > 0)
            {
                if (!await _discount.ApplyDiscountAsync(order.Id, totalDiscount, ct))
                    throw new InvalidOperationException("Discount apply failed");
                order.ApplyDiscount(totalDiscount);
            }
            saga.DiscountApplied = true;
            saga.Status = SagaStatus.DiscountApplied;
            order.MarkDiscountApplied();
            await _db.SaveChangesAsync(ct);

            // Step 3: Process payment
            if (!await _payment.ProcessAsync(order.Id, order.TotalAmount, ct))
                throw new InvalidOperationException("Payment processing failed");

            saga.PaymentProcessed = true;
            saga.Status = SagaStatus.PaymentProcessed;
            order.MarkPaymentProcessed();
            await _db.SaveChangesAsync(ct);

            // Step 4: Complete
            saga.Status = SagaStatus.Completed;
            saga.UpdatedAt = DateTime.UtcNow;
            order.MarkCompleted();
            await _db.SaveChangesAsync(ct);

            // Outbox: write OrderCompletedEvent + OrderCreatedEvent
            await _outbox.WriteAsync(
                new OrderCompletedEvent(order.Id, order.BuyerId, order.TotalAmount, DateTime.UtcNow), ct);

            await _outbox.WriteAsync(
                new Shared.Events.OrderCreatedEvent(order.Id, order.BuyerId, order.TotalAmount, DateTime.UtcNow), ct);

            return saga;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Saga failed for order {OrderId}. Starting compensation.", order.Id);
            saga.FailureReason = ex.Message;
            saga.Status = SagaStatus.Compensating;
            await _db.SaveChangesAsync(ct);

            // Compensate in reverse order
            if (saga.PaymentProcessed)
                await _payment.RefundAsync(order.Id, ct);

            if (saga.DiscountApplied)
                await _discount.ApplyDiscountAsync(order.Id, 0m, ct);

            if (saga.InventoryReserved)
                await _inventory.ReleaseAsync(order.Id, ct);

            order.Cancel(ex.Message);
            saga.Status = SagaStatus.Failed;
            saga.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);

            // Outbox: write OrderFailedEvent
            await _outbox.WriteAsync(new OrderFailedEvent(order.Id, ex.Message, DateTime.UtcNow), ct);

            return saga;
        }
    }
}