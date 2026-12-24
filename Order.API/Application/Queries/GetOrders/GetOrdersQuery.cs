using MediatR;
using Order.API.Application.DTOs;

namespace Order.API.Application.Queries.GetOrders;

public class GetOrdersQuery : IRequest<List<OrderDto>>
{
}