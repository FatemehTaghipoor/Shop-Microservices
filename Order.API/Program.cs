using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Order.API.Application.Commands.CreateOrder;
using Order.API.Application.Contracts;
using Order.API.Infrastructure;
using Order.API.Infrastructure.GrpcClients;
using Order.API.Infrastructure.Idempotency;
using Order.API.Infrastructure.Outbox;
using Order.API.Infrastructure.Persistence;
using Order.API.Infrastructure.Resilience;
using Order.API.Infrastructure.Security;
using Order.API.Sagas;
using Polly;
using Serilog;
using Serilog.Events;
using System.Threading.RateLimiting;

namespace OrderAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
                .MinimumLevel.Override("MassTransit", LogEventLevel.Warning)
                .Enrich.FromLogContext()
                .Enrich.WithMachineName()
                .WriteTo.Console()
                .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
                .CreateLogger();

            builder.Host.UseSerilog();

            builder.Services.AddOpenTelemetry()
                .WithTracing(tracing =>
                {
                    tracing
                        .SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("Order.API"))
                        .AddAspNetCoreInstrumentation()
                        .AddHttpClientInstrumentation()
                        .AddGrpcClientInstrumentation()
                        .AddConsoleExporter();
                });

            builder.Services.AddDbContext<OrderContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("OrderConnection")));

            builder.Services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(typeof(CreateOrderCommand).Assembly));

            builder.Services.AddGrpcClient<Catalog.API.Protos.CatalogGrpc.CatalogGrpcClient>(o =>
            {
                o.Address = new Uri(builder.Configuration["Services:Catalog"]!);
            })
            .AddPolicyHandler(ResiliencePolicies.RetryPolicy)
            .AddPolicyHandler(ResiliencePolicies.CircuitBreakerPolicy);

            builder.Services.AddGrpcClient<Discount.Grpc.DiscountService.DiscountServiceClient>(o =>
            {
                o.Address = new Uri(builder.Configuration["Services:Discount"]!);
            })
            .AddPolicyHandler(ResiliencePolicies.RetryPolicy)
            .AddPolicyHandler(ResiliencePolicies.CircuitBreakerPolicy);

            builder.Services.AddMassTransit(x =>
            {
                x.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host(builder.Configuration["RabbitMq:Host"] ?? "rabbitmq", "/", h =>
                    {
                        h.Username(builder.Configuration["RabbitMq:Username"] ?? "guest");
                        h.Password(builder.Configuration["RabbitMq:Password"] ?? "guest");
                    });
                });
            });

            builder.Services.AddScoped<IOutboxWriter, OutboxWriter>();
            builder.Services.AddHostedService<OutboxPublisherService>();

            builder.Services.AddScoped<IInventoryService, InventoryGrpcClient>();
            builder.Services.AddScoped<IDiscountService, DiscountGrpcClient>();
            builder.Services.AddScoped<IPaymentService, PaymentSimulator>();
            builder.Services.AddScoped<OrderSagaOrchestrator>();
            builder.Services.AddScoped<IIdempotencyService, IdempotencyService>();

            builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
            builder.Services.AddProblemDetails();

            builder.Services.AddHealthChecks()
                .AddDbContextCheck<OrderContext>("database", tags: new[] { "db" });

            builder.Services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = 429;

                options.AddFixedWindowLimiter("fixed", limiterOptions =>
                {
                    limiterOptions.PermitLimit = 10;
                    limiterOptions.Window = TimeSpan.FromSeconds(10);
                    limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                    limiterOptions.QueueLimit = 2;
                });

                options.AddSlidingWindowLimiter("sliding", limiterOptions =>
                {
                    limiterOptions.PermitLimit = 20;
                    limiterOptions.Window = TimeSpan.FromSeconds(30);
                    limiterOptions.SegmentsPerWindow = 3;
                    limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                    limiterOptions.QueueLimit = 5;
                });

                options.AddTokenBucketLimiter("token", limiterOptions =>
                {
                    limiterOptions.TokenLimit = 20;
                    limiterOptions.ReplenishmentPeriod = TimeSpan.FromSeconds(10);
                    limiterOptions.TokensPerPeriod = 5;
                    limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                    limiterOptions.QueueLimit = 2;
                });
            });

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            app.UseExceptionHandler();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseAuthorization();
            app.UseRateLimiter();
            app.UseMiddleware<ApiKeyMiddleware>();
            app.MapControllers();

            app.MapHealthChecks("/health");
            app.MapHealthChecks("/health/ready", new HealthCheckOptions
            {
                Predicate = check => check.Tags.Contains("db")
            });
            app.MapHealthChecks("/health/live", new HealthCheckOptions
            {
                Predicate = _ => false
            });

            try
            {
                Log.Information("Starting Order.API");
                app.Run();
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Order.API terminated unexpectedly");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }
    }
}