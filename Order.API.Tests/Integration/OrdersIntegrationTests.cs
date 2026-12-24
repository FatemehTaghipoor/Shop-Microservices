using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Order.API.Application.Commands.CreateOrder;
using Order.API.Infrastructure.Persistence;

namespace Order.API.Tests.Integration;

public class OrdersIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public OrdersIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        _client.DefaultRequestHeaders.Add("X-Api-Key", "ShopProject-Secret-Key-2026");
    }

    private void ResetDatabase()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<OrderContext>();
        db.Database.EnsureDeleted();
        db.Database.EnsureCreated();
    }

    [Fact]
    public async Task POST_Orders_WithValidCommand_Returns200AndCompleted()
    {
        ResetDatabase();

        var command = new CreateOrderCommand
        {
            BuyerId = "buyer-1",
            Items = new List<CreateOrderItem>
            {
                new() { ProductId = Guid.NewGuid(), ProductName = "Laptop", UnitPrice = 500m, Quantity = 1 }
            }
        };

        var response = await _client.PostAsJsonAsync("/api/Orders", command);
        var body = await response.Content.ReadAsStringAsync();

        // چاپ خطای واقعی
        Assert.True(response.IsSuccessStatusCode, $"Status: {response.StatusCode}\nBody: {body}");
        Assert.Contains("Completed", body);
    }

    [Fact]
    public async Task GET_Orders_ReturnsEmptyList_WhenNoOrders()
    {
        ResetDatabase();

        var response = await _client.GetAsync("/api/Orders");
        var body = await response.Content.ReadAsStringAsync();

        // چاپ خطای واقعی
        Assert.True(response.IsSuccessStatusCode, $"Status: {response.StatusCode}\nBody: {body}");
        Assert.Contains("[]", body);
    }

    [Fact]
    public async Task GET_Health_Live_Returns200()
    {
        var response = await _client.GetAsync("/health/live");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}