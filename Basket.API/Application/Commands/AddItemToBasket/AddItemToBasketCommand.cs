using MediatR;

namespace Basket.API.Application.Commands.AddItemToBasket;

public class AddItemToBasketCommand : IRequest<bool>
{
    public string BuyerId { get; set; } = string.Empty;
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}