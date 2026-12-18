using Order.API.Application.Contracts;

namespace Order.API.Infrastructure.GrpcClients;

public class PaymentSimulator : IPaymentService
{
    private readonly ILogger<PaymentSimulator> _logger;

    public PaymentSimulator(ILogger<PaymentSimulator> logger) => _logger = logger;

    public async Task<bool> ProcessAsync(Guid orderId, decimal amount, CancellationToken ct = default)
    {
        _logger.LogInformation("Processing payment {Amount} for order {OrderId}", amount, orderId);
        await Task.Delay(10, ct);
        return amount <= 1000m; // شبیه‌سازی شکست برای مبالغ بالا
    }

    public async Task<bool> RefundAsync(Guid orderId, CancellationToken ct = default)
    {
        _logger.LogInformation("Refunding payment for order {OrderId}", orderId);
        await Task.Delay(10, ct);
        return true;
    }
}