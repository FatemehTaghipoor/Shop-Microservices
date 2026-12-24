using Basket.API.Application.Commands.AddItemToBasket;
using Basket.API.Domain.AggregatesModel.BasketAggregate;
using Basket.API.Infrastructure.Redis;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Basket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("fixed")]
public class BasketController : ControllerBase
{
    private readonly IBasketRepository _basketRepo;
    private readonly IMediator _mediator;

    public BasketController(IBasketRepository basketRepo, IMediator mediator)
    {
        _basketRepo = basketRepo;
        _mediator = mediator;
    }

    [HttpGet("{buyerId}")]
    public async Task<ActionResult<CustomerBasket>> Get(string buyerId)
    {
        var basket = await _basketRepo.GetBasketAsync(buyerId);
        return basket is null ? NotFound() : Ok(basket);
    }

    [HttpPost("{buyerId}/items")]
    public async Task<IActionResult> AddItem(string buyerId, [FromBody] AddItemRequest request)
    {
        var command = new AddItemToBasketCommand
        {
            BuyerId = buyerId,
            ProductId = request.ProductId,
            Quantity = request.Quantity
        };
        await _mediator.Send(command);
        return Ok();
    }

    [HttpDelete("{buyerId}")]
    public async Task<IActionResult> Delete(string buyerId)
    {
        var deleted = await _basketRepo.DeleteBasketAsync(buyerId);
        return deleted ? Ok() : NotFound();
    }
}

public record AddItemRequest(int ProductId, int Quantity);