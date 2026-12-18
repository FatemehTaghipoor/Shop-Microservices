namespace Order.API.Application.Contracts;

public interface IInventoryService
{
    Task<bool> ReserveAsync(Guid orderId, Guid productId, int quantity, CancellationToken ct = default);
    Task<bool> ReleaseAsync(Guid orderId, CancellationToken ct = default);
}