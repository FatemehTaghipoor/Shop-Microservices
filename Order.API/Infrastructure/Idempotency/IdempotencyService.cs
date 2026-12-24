using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Order.API.Infrastructure.Persistence;

namespace Order.API.Infrastructure.Idempotency;

public interface IIdempotencyService
{
    Task<string?> GetStoredResponseAsync(string key, CancellationToken ct = default);
    Task StoreResponseAsync(string key, Guid orderId, object response, CancellationToken ct = default);
}

public class IdempotencyService : IIdempotencyService
{
    private readonly OrderContext _db;

    public IdempotencyService(OrderContext db) => _db = db;

    public async Task<string?> GetStoredResponseAsync(string key, CancellationToken ct = default)
    {
        var record = await _db.IdempotencyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Key == key, ct);
        return record?.ResponseJson;
    }

    public async Task StoreResponseAsync(string key, Guid orderId, object response, CancellationToken ct = default)
    {
        var record = new IdempotencyRecord
        {
            Key = key,
            OrderId = orderId,
            ResponseJson = JsonSerializer.Serialize(response)
        };
        _db.IdempotencyRecords.Add(record);
        await _db.SaveChangesAsync(ct);
    }
}