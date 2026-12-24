using Basket.API.EventHandlers;
using Basket.API.Infrastructure.Redis;
using MassTransit;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Shared.Events;

namespace Basket.API.Tests.EventHandlers;

public class OrderCreatedConsumerTests
{
    [Fact]
    public async Task Consume_ClearsBasket()
    {
        var basketRepo = new Mock<IBasketRepository>();
        basketRepo.Setup(r => r.DeleteBasketAsync("buyer-1")).ReturnsAsync(true);

        var consumer = new OrderCreatedConsumer(
            basketRepo.Object,
            NullLogger<OrderCreatedConsumer>.Instance);

        var ev = new OrderCreatedEvent(Guid.NewGuid(), "buyer-1", 500m, DateTime.UtcNow);
        var context = new Mock<ConsumeContext<OrderCreatedEvent>>();
        context.Setup(c => c.Message).Returns(ev);

        await consumer.Consume(context.Object);

        basketRepo.Verify(r => r.DeleteBasketAsync("buyer-1"), Times.Once);
    }
}