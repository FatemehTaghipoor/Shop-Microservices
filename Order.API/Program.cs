using MediatR;
using Microsoft.EntityFrameworkCore;
using Order.API.Application.Commands.CreateOrder;
using Order.API.Application.Contracts;
using Order.API.Infrastructure;
using Order.API.Infrastructure.GrpcClients;
using Order.API.Infrastructure.Persistence;
using Order.API.Infrastructure.Resilience;
using Order.API.Infrastructure.Security;
using Order.API.Sagas;
using Polly;

var builder = WebApplication.CreateBuilder(args);

// EF Core
builder.Services.AddDbContext<OrderContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("OrderConnection")));

// MediatR
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(CreateOrderCommand).Assembly));

// gRPC Clients with Resilience (Retry + CircuitBreaker)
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

// Application services
builder.Services.AddScoped<IInventoryService, InventoryGrpcClient>();
builder.Services.AddScoped<IDiscountService, DiscountGrpcClient>();
builder.Services.AddScoped<IPaymentService, PaymentSimulator>();
builder.Services.AddScoped<OrderSagaOrchestrator>();

// Global exception handling
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseExceptionHandler();

// Auto-migrate on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<OrderContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.UseMiddleware<ApiKeyMiddleware>();
app.MapControllers();

app.Run();