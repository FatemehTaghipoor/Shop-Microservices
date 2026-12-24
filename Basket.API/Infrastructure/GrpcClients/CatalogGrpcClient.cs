using Catalog.API.Protos;

namespace Basket.API.Infrastructure.GrpcClients;

public class CatalogGrpcClient
{
    private readonly CatalogGrpc.CatalogGrpcClient _client;

    public CatalogGrpcClient(CatalogGrpc.CatalogGrpcClient client) => _client = client;

    public async Task<ProductResponse> GetProductAsync(int productId, CancellationToken ct = default)
    {
        return await _client.GetProductAsync(new GetProductRequest { ProductId = productId }, cancellationToken: ct);
    }
}