using Order.API.Events;
using Order.API.Infrastructure.Outbox;
using Order.API.Tests.Helpers;

namespace Order.API.Tests.Outbox;

public class OutboxWriterTests
{
    [Fact]
    public async Task WriteAsync_PersistsMessageToDb()
    {
        var db = InMemoryContextFactory.Create();
        var writer = new OutboxWriter(db);
        var ev = new OrderCompletedEvent(Guid.NewGuid(), "buyer-1", 500m, DateTime.UtcNow);

        await writer.WriteAsync(ev);

        var msg = Assert.Single(db.OutboxMessages);
        Assert.Contains("OrderCompletedEvent", msg.Type);
        Assert.Null(msg.ProcessedAt);
    }
}