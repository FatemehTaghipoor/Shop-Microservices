namespace Order.API.Infrastructure.Outbox;

public interface IOutboxWriter
{
    Task WriteAsync<T>(T @event, CancellationToken ct = default);
}