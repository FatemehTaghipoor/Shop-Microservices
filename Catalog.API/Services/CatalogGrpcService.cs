using Catalog.API.Infrastructure;
using Catalog.API.Protos;
using Grpc.Core;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Services;

public class CatalogGrpcService : CatalogGrpc.CatalogGrpcBase
{
    private readonly CatalogContext _db;
    private readonly ILogger<CatalogGrpcService> _logger;

    public CatalogGrpcService(CatalogContext db, ILogger<CatalogGrpcService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public override async Task<ReserveInventoryResponse> ReserveInventory(
        ReserveInventoryRequest request, ServerCallContext context)
    {
        if (!int.TryParse(request.ProductId, out var productId))
            return new ReserveInventoryResponse { Success = false, Message = "Invalid product id" };

        var item = await _db.CatalogItems.FirstOrDefaultAsync(i => i.Id == productId, context.CancellationToken);
        if (item is null)
            return new ReserveInventoryResponse { Success = false, Message = "Product not found" };

        // TODO: متد کاهش موجودی رو با اسم واقعی توی CatalogItem هماهنگ کن
        if (item.AvailableStock < request.Quantity)
            return new ReserveInventoryResponse { Success = false, Message = "Insufficient stock" };

        item.RemoveStock(request.Quantity);
        await _db.SaveChangesAsync(context.CancellationToken);

        _logger.LogInformation("Reserved {Qty} of product {ProductId} for order {OrderId}",
            request.Quantity, productId, request.OrderId);

        return new ReserveInventoryResponse { Success = true, Message = "Reserved" };
    }

    public override async Task<ReleaseInventoryResponse> ReleaseInventory(
        ReleaseInventoryRequest request, ServerCallContext context)
    {
        // TODO: روز ۲۱ کاملش می‌کنیم (با جدول StockReservations)
        _logger.LogInformation("Release inventory for order {OrderId}", request.OrderId);
        return new ReleaseInventoryResponse { Success = true, Message = "Released" };
    }
}