namespace Order.API.Application.Contracts;

public interface IPaymentService
{
    Task<bool> ProcessAsync(Guid orderId, decimal amount, CancellationToken ct = default);
    Task<bool> RefundAsync(Guid orderId, CancellationToken ct = default);
}