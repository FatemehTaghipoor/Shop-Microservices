using Basket.API.Domain.AggregatesModel.BasketAggregate;

namespace Basket.API.Infrastructure.Redis;

public interface IBasketRepository
{
    Task<CustomerBasket?> GetBasketAsync(string buyerId);
    Task<CustomerBasket> UpdateBasketAsync(CustomerBasket basket);
    Task<bool> DeleteBasketAsync(string buyerId);
}