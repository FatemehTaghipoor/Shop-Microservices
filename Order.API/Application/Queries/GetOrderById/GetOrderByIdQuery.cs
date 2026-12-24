using MediatR;
using Order.API.Application.DTOs;

namespace Order.API.Application.Queries.GetOrderById;

public class GetOrderByIdQuery : IRequest<OrderDto?>
{
    public Guid OrderId { get; set; }
}