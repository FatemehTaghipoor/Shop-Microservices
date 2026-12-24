namespace Order.API.Infrastructure.Idempotency;

public class IdempotencyRecord
{
    public string Key { get; set; } = string.Empty;
    public Guid OrderId { get; set; }
    public string ResponseJson { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}