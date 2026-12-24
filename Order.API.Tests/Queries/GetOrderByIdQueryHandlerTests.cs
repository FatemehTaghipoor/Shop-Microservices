using Order.API.Application.Queries.GetOrderById;
using Order.API.Domain.AggregatesModel.OrderAggregate;
using Order.API.Tests.Helpers;
using OrderEntity = Order.API.Domain.AggregatesModel.OrderAggregate.Order;

namespace Order.API.Tests.Queries;

public class GetOrderByIdQueryHandlerTests
{
    [Fact]
    public async Task Handle_WhenOrderExists_ReturnsOrderDto()
    {
        // Arrange
        var db = InMemoryContextFactory.Create();
        var order = new OrderEntity("buyer-1", new[] { new OrderItem(Guid.NewGuid(), "Laptop", 500m, 2) });
        db.Orders.Add(order);
        await db.SaveChangesAsync();

        var handler = new GetOrderByIdQueryHandler(db);

        // Act
        var result = await handler.Handle(new GetOrderByIdQuery { OrderId = order.Id }, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(order.Id, result!.Id);
        Assert.Equal("buyer-1", result.BuyerId);
        Assert.Single(result.Items);
        Assert.Equal(1000m, result.TotalAmount);
    }

    [Fact]
    public async Task Handle_WhenOrderNotFound_ReturnsNull()
    {
        var db = InMemoryContextFactory.Create();
        var handler = new GetOrderByIdQueryHandler(db);

        var result = await handler.Handle(new GetOrderByIdQuery { OrderId = Guid.NewGuid() }, CancellationToken.None);

        Assert.Null(result);
    }
}