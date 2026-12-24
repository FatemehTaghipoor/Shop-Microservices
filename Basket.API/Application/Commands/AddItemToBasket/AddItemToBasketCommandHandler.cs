using Basket.API.Domain.AggregatesModel.BasketAggregate;
using Basket.API.Infrastructure.GrpcClients;
using Basket.API.Infrastructure.Redis;
using MediatR;

namespace Basket.API.Application.Commands.AddItemToBasket;

public class AddItemToBasketCommandHandler : IRequestHandler<AddItemToBasketCommand, bool>
{
    private readonly IBasketRepository _basketRepo;
    private readonly CatalogGrpcClient _catalog;

    public AddItemToBasketCommandHandler(IBasketRepository basketRepo, CatalogGrpcClient catalog)
    {
        _basketRepo = basketRepo;
        _catalog = catalog;
    }

    public async Task<bool> Handle(AddItemToBasketCommand request, CancellationToken ct)
    {
        var basket = await _basketRepo.GetBasketAsync(request.BuyerId) ?? new CustomerBasket { BuyerId = request.BuyerId };

        var product = await _catalog.GetProductAsync(request.ProductId, ct);

        var existing = basket.Items.FirstOrDefault(i => i.ProductId == request.ProductId);
        if (existing is not null)
        {
            existing.Quantity += request.Quantity;
        }
        else
        {
            basket.Items.Add(new BasketItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                UnitPrice = (decimal)product.Price,
                Quantity = request.Quantity
            });
        }

        await _basketRepo.UpdateBasketAsync(basket);
        return true;
    }
}