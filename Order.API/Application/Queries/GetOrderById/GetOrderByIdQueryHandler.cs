using MediatR;
using Microsoft.EntityFrameworkCore;
using Order.API.Application.DTOs;
using Order.API.Infrastructure.Persistence;

namespace Order.API.Application.Queries.GetOrderById;

public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderDto?>
{
    private readonly OrderContext _db;

    public GetOrderByIdQueryHandler(OrderContext db) => _db = db;

    public async Task<OrderDto?> Handle(GetOrderByIdQuery request, CancellationToken ct)
    {
        var order = await _db.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, ct);

        if (order is null) return null;

        return new OrderDto
        {
            Id = order.Id,
            BuyerId = order.BuyerId,
            Status = order.Status.ToString(),
            TotalAmount = order.TotalAmount,
            CreatedAt = order.CreatedAt,
            FailureReason = order.FailureReason,
            Items = order.Items.Select(i => new OrderItemDto
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity,
                Total = i.UnitPrice * i.Quantity
            }).ToList()
        };
    }
}