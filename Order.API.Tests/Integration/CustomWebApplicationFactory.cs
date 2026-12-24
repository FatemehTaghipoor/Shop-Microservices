using MassTransit;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Order.API.Application.Contracts;
using Order.API.Infrastructure.GrpcClients;
using Order.API.Infrastructure.Outbox;
using Order.API.Infrastructure.Persistence;

namespace Order.API.Tests.Integration;

public class CustomWebApplicationFactory : WebApplicationFactory<OrderAPI.Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var dbDescriptors = services
                .Where(d => d.ServiceType == typeof(DbContextOptions<OrderContext>)
                         || d.ServiceType == typeof(DbContextOptions)
                         || d.ServiceType == typeof(OrderContext))
                .ToList();

            foreach (var d in dbDescriptors)
                services.Remove(d);

            services.AddDbContext<OrderContext>(options =>
            {
                options.UseInMemoryDatabase("OrderTestDb");
            });

            var outboxDescriptor = services.FirstOrDefault(d =>
                d.ServiceType == typeof(IHostedService)
                && d.ImplementationType == typeof(OutboxPublisherService));
            if (outboxDescriptor != null)
                services.Remove(outboxDescriptor);

            var mtDescriptors = services
                .Where(d => d.ServiceType.Namespace?.StartsWith("MassTransit") == true
                         || d.ServiceType == typeof(IBus)
                         || d.ServiceType == typeof(IBusControl)
                         || d.ServiceType == typeof(IPublishEndpoint))
                .ToList();

            foreach (var d in mtDescriptors)
                services.Remove(d);

            services.AddMassTransit(x =>
            {
                x.UsingInMemory((context, cfg) =>
                {
                    cfg.ConfigureEndpoints(context);
                });
            });

            services.AddScoped<IInventoryService, FakeInventoryService>();
            services.AddScoped<IDiscountService, FakeDiscountService>();
            services.AddScoped<IPaymentService, PaymentSimulator>();
        });
    }
}

public class FakeInventoryService : IInventoryService
{
    public Task<bool> ReserveAsync(Guid orderId, Guid productId, int quantity, CancellationToken ct = default) => Task.FromResult(true);
    public Task<bool> ReleaseAsync(Guid orderId, CancellationToken ct = default) => Task.FromResult(true);
}

public class FakeDiscountService : IDiscountService
{
    public Task<decimal> GetDiscountAsync(Guid productId, CancellationToken ct = default) => Task.FromResult(0m);
    public Task<bool> ApplyDiscountAsync(Guid orderId, decimal amount, CancellationToken ct = default) => Task.FromResult(true);
}