using Catalog.API.Domain.SeedWork;

namespace Catalog.API.Domain.AggregatesModel.CatalogAggregate;

public class StockReservation : Entity
{
    public int ProductId { get; private set; }
    public string OrderId { get; private set; }
    public int Quantity { get; private set; }
    public DateTime ReservedAt { get; private set; }

    public StockReservation(int productId, string orderId, int quantity)
    {
        ProductId = productId;
        OrderId = orderId;
        Quantity = quantity;
        ReservedAt = DateTime.UtcNow;
    }
}