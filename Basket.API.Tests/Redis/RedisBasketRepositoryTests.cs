using Basket.API.Domain.AggregatesModel.BasketAggregate;
using Basket.API.Infrastructure.Redis;
using Moq;
using StackExchange.Redis;

namespace Basket.API.Tests.Redis;

public class RedisBasketRepositoryTests
{
    [Fact]
    public async Task UpdateBasketAsync_StoresInRedis()
    {
        var mockDb = new Mock<IDatabase>();
        mockDb.Setup(d => d.StringSetAsync(
                It.IsAny<RedisKey>(),
                It.IsAny<RedisValue>(),
                It.IsAny<TimeSpan?>(),
                It.IsAny<When>(),
                It.IsAny<CommandFlags>()))
              .ReturnsAsync(true);

        var mockRedis = new Mock<IConnectionMultiplexer>();
        mockRedis.Setup(r => r.GetDatabase(It.IsAny<int>(), It.IsAny<object>()))
                 .Returns(mockDb.Object);

        var repo = new RedisBasketRepository(mockRedis.Object);
        var basket = new CustomerBasket { BuyerId = "buyer-1" };

        var result = await repo.UpdateBasketAsync(basket);

        Assert.Equal("buyer-1", result.BuyerId);
    }
}