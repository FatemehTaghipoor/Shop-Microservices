using System.Text.Json;
using Basket.API.Domain.AggregatesModel.BasketAggregate;
using StackExchange.Redis;

namespace Basket.API.Infrastructure.Redis;

public class RedisBasketRepository : IBasketRepository
{
    private readonly IDatabase _database;

    public RedisBasketRepository(IConnectionMultiplexer redis)
    {
        _database = redis.GetDatabase();
    }

    public async Task<CustomerBasket?> GetBasketAsync(string buyerId)
    {
        var data = await _database.StringGetAsync(buyerId);
        if (data.IsNullOrEmpty) return null;
        return JsonSerializer.Deserialize<CustomerBasket>(data!);
    }

    public async Task<CustomerBasket> UpdateBasketAsync(CustomerBasket basket)
    {
        var created = await _database.StringSetAsync(
            basket.BuyerId,
            JsonSerializer.Serialize(basket),
            expiry: null,
            when: When.Always,
            flags: CommandFlags.None);

        if (!created)
            throw new InvalidOperationException("Problem saving basket to Redis");

        return basket;
    }

    public async Task<bool> DeleteBasketAsync(string buyerId)
    {
        return await _database.KeyDeleteAsync(buyerId);
    }
}