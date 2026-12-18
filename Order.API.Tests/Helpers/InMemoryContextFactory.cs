using Microsoft.EntityFrameworkCore;
using Order.API.Infrastructure.Persistence;

namespace Order.API.Tests.Helpers;

public static class InMemoryContextFactory
{
    public static OrderContext Create()
    {
        var options = new DbContextOptionsBuilder<OrderContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new OrderContext(options);
    }
}