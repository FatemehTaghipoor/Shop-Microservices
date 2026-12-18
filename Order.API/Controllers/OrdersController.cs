using MediatR;
using Microsoft.AspNetCore.Mvc;
using Order.API.Application.Commands.CreateOrder;

namespace Order.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrdersController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderCommand command, CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        return result.Status == "Completed" ? Ok(result) : StatusCode(500, result);
    }
}