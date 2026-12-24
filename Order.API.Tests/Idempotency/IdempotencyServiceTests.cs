using Order.API.Infrastructure.Idempotency;
using Order.API.Tests.Helpers;

namespace Order.API.Tests.Idempotency;

public class IdempotencyServiceTests
{
    [Fact]
    public async Task StoreResponseAsync_ThenGet_ReturnsSameResponse()
    {
        var db = InMemoryContextFactory.Create();
        var service = new IdempotencyService(db);
        var orderId = Guid.NewGuid();
        var response = new { OrderId = orderId, Status = "Completed" };

        await service.StoreResponseAsync("key-123", orderId, response);
        var stored = await service.GetStoredResponseAsync("key-123");

        Assert.NotNull(stored);
        Assert.Contains(orderId.ToString(), stored);
    }

    [Fact]
    public async Task GetStoredResponseAsync_WhenKeyNotFound_ReturnsNull()
    {
        var db = InMemoryContextFactory.Create();
        var service = new IdempotencyService(db);

        var stored = await service.GetStoredResponseAsync("non-existent-key");

        Assert.Null(stored);
    }
}