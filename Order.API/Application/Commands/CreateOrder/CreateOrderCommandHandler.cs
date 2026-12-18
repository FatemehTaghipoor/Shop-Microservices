using MediatR;
using Order.API.Domain.AggregatesModel.OrderAggregate;
using Order.API.Infrastructure.Persistence;
using Order.API.Sagas;
using OrderEntity = Order.API.Domain.AggregatesModel.OrderAggregate.Order;

namespace Order.API.Application.Commands.CreateOrder;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, CreateOrderResult>
{
    private readonly OrderContext _db;
    private readonly OrderSagaOrchestrator _orchestrator;

    public CreateOrderCommandHandler(OrderContext db, OrderSagaOrchestrator orchestrator)
    {
        _db = db;
        _orchestrator = orchestrator;
    }

    public async Task<CreateOrderResult> Handle(CreateOrderCommand request, CancellationToken ct)
    {
        var items = request.Items.Select(i => new OrderItem(i.ProductId, i.ProductName, i.UnitPrice, i.Quantity)).ToList();
        var order = new OrderEntity(request.BuyerId, items);

        _db.Orders.Add(order);
        await _db.SaveChangesAsync(ct);

        var saga = await _orchestrator.ExecuteAsync(order, ct);

        return new CreateOrderResult
        {
            OrderId = order.Id,
            Status = saga.Status.ToString(),
            FailureReason = saga.FailureReason
        };
    }
}