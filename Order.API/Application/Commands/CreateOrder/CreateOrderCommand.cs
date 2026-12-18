using MediatR;

namespace Order.API.Application.Commands.CreateOrder;

public class CreateOrderCommand : IRequest<CreateOrderResult>
{
    public string BuyerId { get; set; } = string.Empty;
    public List<CreateOrderItem> Items { get; set; } = new();
}

public class CreateOrderItem
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
}

public class CreateOrderResult
{
    public Guid OrderId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? FailureReason { get; set; }
}