using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Order.API.Application.Contracts;
using Order.API.Domain.AggregatesModel.OrderAggregate;
using Order.API.Sagas;
using Order.API.Tests.Helpers;
using OrderEntity = Order.API.Domain.AggregatesModel.OrderAggregate.Order;

namespace Order.API.Tests.Sagas;

public class OrderSagaOrchestratorResilienceTests
{
    [Fact]
    public async Task ExecuteAsync_WhenInventoryThrows_ReturnsFailedGracefully()
    {
        var inventory = new Mock<IInventoryService>();
        var discount = new Mock<IDiscountService>();
        var payment = new Mock<IPaymentService>();

        inventory.Setup(i => i.ReserveAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
                 .ThrowsAsync(new Grpc.Core.RpcException(new Grpc.Core.Status(Grpc.Core.StatusCode.Unavailable, "Catalog down")));

        var db = InMemoryContextFactory.Create();
        var orchestrator = new OrderSagaOrchestrator(
            inventory.Object, discount.Object, payment.Object, db,
            NullLogger<OrderSagaOrchestrator>.Instance);

        var order = new OrderEntity("buyer-1", new[] { new OrderItem(Guid.NewGuid(), "Laptop", 500m, 1) });
        db.Orders.Add(order);
        await db.SaveChangesAsync();

        var saga = await orchestrator.ExecuteAsync(order);

        Assert.Equal(SagaStatus.Failed, saga.Status);
        Assert.Contains("Unavailable", saga.FailureReason);
    }
}