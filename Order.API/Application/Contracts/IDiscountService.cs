namespace Order.API.Application.Contracts;

public interface IDiscountService
{
    Task<decimal> GetDiscountAsync(Guid productId, CancellationToken ct = default);
    Task<bool> ApplyDiscountAsync(Guid orderId, decimal amount, CancellationToken ct = default);
}