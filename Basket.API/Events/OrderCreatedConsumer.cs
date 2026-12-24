using Basket.API.Infrastructure.Redis;
using MassTransit;
using Shared.Events;

namespace Basket.API.EventHandlers;

public class OrderCreatedConsumer : IConsumer<OrderCreatedEvent>
{
    private readonly IBasketRepository _basketRepo;
    private readonly ILogger<OrderCreatedConsumer> _logger;

    public OrderCreatedConsumer(IBasketRepository basketRepo, ILogger<OrderCreatedConsumer> logger)
    {
        _basketRepo = basketRepo;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<OrderCreatedEvent> context)
    {
        var ev = context.Message;
        _logger.LogInformation("Order {OrderId} created for buyer {BuyerId}. Clearing basket.",
            ev.OrderId, ev.BuyerId);

        await _basketRepo.DeleteBasketAsync(ev.BuyerId);
    }
}