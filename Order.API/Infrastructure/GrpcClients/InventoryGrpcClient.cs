using Catalog.API.Protos;
using Order.API.Application.Contracts;

namespace Order.API.Infrastructure.GrpcClients;

public class InventoryGrpcClient : IInventoryService
{
    private readonly CatalogGrpc.CatalogGrpcClient _client;
    private readonly ILogger<InventoryGrpcClient> _logger;

    public InventoryGrpcClient(CatalogGrpc.CatalogGrpcClient client, ILogger<InventoryGrpcClient> logger)
    {
        _client = client;
        _logger = logger;
    }

    public async Task<bool> ReserveAsync(Guid orderId, Guid productId, int quantity, CancellationToken ct = default)
    {
        try
        {
            var response = await _client.ReserveInventoryAsync(new ReserveInventoryRequest
            {
                OrderId = orderId.ToString(),
                ProductId = productId.ToString(),
                Quantity = quantity
            }, cancellationToken: ct);
            return response.Success;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Inventory reserve failed for order {OrderId}", orderId);
            return false;
        }
    }

    public async Task<bool> ReleaseAsync(Guid orderId, CancellationToken ct = default)
    {
        try
        {
            var response = await _client.ReleaseInventoryAsync(new ReleaseInventoryRequest
            {
                OrderId = orderId.ToString()
            }, cancellationToken: ct);
            return response.Success;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Inventory release failed for order {OrderId}", orderId);
            return false;
        }
    }
}