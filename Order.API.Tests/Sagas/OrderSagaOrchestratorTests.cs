using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Order.API.Application.Contracts;
using Order.API.Domain.AggregatesModel.OrderAggregate;
using Order.API.Infrastructure.Outbox;
using Order.API.Sagas;
using Order.API.Tests.Helpers;
using OrderEntity = Order.API.Domain.AggregatesModel.OrderAggregate.Order;

namespace Order.API.Tests.Sagas;

public class OrderSagaOrchestratorTests
{
    private readonly Mock<IInventoryService> _inventory = new();
    private readonly Mock<IDiscountService> _discount = new();
    private readonly Mock<IPaymentService> _payment = new();
    private readonly Mock<IOutboxWriter> _outbox = new();
    private readonly ILogger<OrderSagaOrchestrator> _logger = NullLogger<OrderSagaOrchestrator>.Instance;

    private OrderSagaOrchestrator CreateOrchestrator(out Infrastructure.Persistence.OrderContext db)
    {
        db = InMemoryContextFactory.Create();
        return new OrderSagaOrchestrator(
            _inventory.Object,
            _discount.Object,
            _payment.Object,
            _outbox.Object,
            db,
            _logger);
    }

    private static OrderEntity CreateSampleOrder()
    {
        var items = new[]
        {
            new OrderItem(Guid.NewGuid(), "Laptop", 500m, 1)
        };
        return new OrderEntity("buyer-1", items);
    }

    [Fact]
    public async Task ExecuteAsync_WhenAllStepsSucceed_ReturnsCompleted()
    {
        var order = CreateSampleOrder();
        var orchestrator = CreateOrchestrator(out var db);
        db.Orders.Add(order);
        await db.SaveChangesAsync();

        _inventory.Setup(i => i.ReserveAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
                  .ReturnsAsync(true);
        _discount.Setup(d => d.GetDiscountAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                 .ReturnsAsync(50m);
        _discount.Setup(d => d.ApplyDiscountAsync(It.IsAny<Guid>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()))
                 .ReturnsAsync(true);
        _payment.Setup(p => p.ProcessAsync(It.IsAny<Guid>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

        var saga = await orchestrator.ExecuteAsync(order);

        Assert.Equal(SagaStatus.Completed, saga.Status);
        Assert.True(saga.InventoryReserved);
        Assert.True(saga.DiscountApplied);
        Assert.True(saga.PaymentProcessed);
        Assert.Null(saga.FailureReason);
    }

    [Fact]
    public async Task ExecuteAsync_WhenPaymentFails_CompensatesAndReturnsFailed()
    {
        var order = CreateSampleOrder();
        var orchestrator = CreateOrchestrator(out var db);
        db.Orders.Add(order);
        await db.SaveChangesAsync();

        _inventory.Setup(i => i.ReserveAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
                  .ReturnsAsync(true);
        _discount.Setup(d => d.GetDiscountAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                 .ReturnsAsync(0m);
        _discount.Setup(d => d.ApplyDiscountAsync(It.IsAny<Guid>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()))
                 .ReturnsAsync(true);
        _payment.Setup(p => p.ProcessAsync(It.IsAny<Guid>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

        _inventory.Setup(i => i.ReleaseAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                  .ReturnsAsync(true);
        _payment.Setup(p => p.RefundAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

        var saga = await orchestrator.ExecuteAsync(order);

        Assert.Equal(SagaStatus.Failed, saga.Status);
        Assert.True(saga.InventoryReserved);
        Assert.True(saga.DiscountApplied);
        Assert.False(saga.PaymentProcessed);
        Assert.Contains("Payment", saga.FailureReason);

        _inventory.Verify(i => i.ReleaseAsync(order.Id, It.IsAny<CancellationToken>()), Times.Once);
        _payment.Verify(p => p.RefundAsync(order.Id, It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ExecuteAsync_WhenInventoryFails_ReturnsFailedWithoutCompensation()
    {
        var order = CreateSampleOrder();
        var orchestrator = CreateOrchestrator(out var db);
        db.Orders.Add(order);
        await db.SaveChangesAsync();

        _inventory.Setup(i => i.ReserveAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
                  .ReturnsAsync(false);

        var saga = await orchestrator.ExecuteAsync(order);

        Assert.Equal(SagaStatus.Failed, saga.Status);
        Assert.False(saga.InventoryReserved);
        Assert.False(saga.PaymentProcessed);
        Assert.Contains("Inventory", saga.FailureReason);

        _inventory.Verify(i => i.ReleaseAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
        _payment.Verify(p => p.RefundAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}