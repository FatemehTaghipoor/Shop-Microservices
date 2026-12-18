using Discount.Grpc;
using Order.API.Application.Contracts;

namespace Order.API.Infrastructure.GrpcClients;

public class DiscountGrpcClient : IDiscountService
{
    private readonly DiscountService.DiscountServiceClient _client;
    private readonly ILogger<DiscountGrpcClient> _logger;

    public DiscountGrpcClient(DiscountService.DiscountServiceClient client, ILogger<DiscountGrpcClient> logger)
    {
        _client = client;
        _logger = logger;
    }

    public async Task<decimal> GetDiscountAsync(Guid productId, CancellationToken ct = default)
    {
        try
        {
            var response = await _client.GetDiscountAsync(new GetDiscountRequest
            {
                CatalogId = Convert.ToInt32(productId.ToString().GetHashCode())
            }, cancellationToken: ct);
            return (decimal)response.Amount;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Discount service unavailable for product {ProductId}. Returning 0.", productId);
            return 0m;
        }
    }

    public Task<bool> ApplyDiscountAsync(Guid orderId, decimal amount, CancellationToken ct = default)
    {
        _logger.LogInformation("Apply discount {Amount} for order {OrderId}", amount, orderId);
        return Task.FromResult(true);
    }
}