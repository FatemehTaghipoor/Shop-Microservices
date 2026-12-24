using System.Text.Json;
using Order.API.Infrastructure.Persistence;

namespace Order.API.Infrastructure.Outbox;

public class OutboxWriter : IOutboxWriter
{
    private readonly OrderContext _db;

    public OutboxWriter(OrderContext db) => _db = db;

    public async Task WriteAsync<T>(T @event, CancellationToken ct = default)
    {
        var message = new OutboxMessage
        {
            Type = typeof(T).AssemblyQualifiedName!,
            Payload = JsonSerializer.Serialize(@event)
        };
        _db.OutboxMessages.Add(message);
        await _db.SaveChangesAsync(ct);
    }
}