using Dapper;
using Discount.API.Events;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Npgsql;

namespace Discount.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("fixed")]
public class DiscountController : ControllerBase
{
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly IConfiguration _config;

    public DiscountController(IPublishEndpoint publishEndpoint, IConfiguration config)
    {
        _publishEndpoint = publishEndpoint;
        _config = config;
    }

    [HttpPost]
    public async Task<IActionResult> CreateDiscount([FromBody] DiscountCreatedEvent discountEvent)
    {
        var connectionString = _config.GetConnectionString("DefaultConnection");
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = "INSERT INTO Discounts (catalog_id, amount) VALUES (@CatalogId, @Amount)";
        connection.Execute(sql, new { CatalogId = discountEvent.CatalogId, Amount = discountEvent.Amount });

        await _publishEndpoint.Publish(discountEvent);

        return Ok();
    }
}