using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Order.API.Application.Commands.CreateOrder;
using Order.API.Application.DTOs;
using Order.API.Application.Queries.GetOrderById;
using Order.API.Application.Queries.GetOrders;
using Order.API.Infrastructure.Idempotency;

namespace Order.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("fixed")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IIdempotencyService _idempotency;

    public OrdersController(IMediator mediator, IIdempotencyService idempotency)
    {
        _mediator = mediator;
        _idempotency = idempotency;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderCommand command, CancellationToken ct)
    {
        var key = Request.Headers["Idempotency-Key"].FirstOrDefault();

        if (!string.IsNullOrWhiteSpace(key))
        {
            var stored = await _idempotency.GetStoredResponseAsync(key, ct);
            if (stored is not null)
                return Content(stored, "application/json");
        }

        var result = await _mediator.Send(command, ct);

        if (!string.IsNullOrWhiteSpace(key) && result.Status == "Completed")
            await _idempotency.StoreResponseAsync(key, result.OrderId, result, ct);

        return result.Status == "Completed" ? Ok(result) : StatusCode(500, result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OrderDto>> GetById(Guid id, CancellationToken ct)
    {
        var order = await _mediator.Send(new GetOrderByIdQuery { OrderId = id }, ct);
        return order is null ? NotFound() : Ok(order);
    }

    [HttpGet]
    public async Task<ActionResult<List<OrderDto>>> GetAll(CancellationToken ct)
    {
        var orders = await _mediator.Send(new GetOrdersQuery(), ct);
        return Ok(orders);
    }
}