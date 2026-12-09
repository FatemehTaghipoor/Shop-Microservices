using Dapper;
using Discount.API.Events;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace Discount.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiscountController : ControllerBase
    {
        private readonly IDbConnection _dbConnection;
        private readonly IPublishEndpoint _publishEndpoint;

        public DiscountController(IDbConnection dbConnection, IPublishEndpoint publishEndpoint)
        {
            _dbConnection = dbConnection;
            _publishEndpoint = publishEndpoint;
        }

        [HttpPost]
        public async Task<IActionResult> CreateDiscount([FromBody] DiscountCreatedEvent discountEvent)
        {
            // 1. ذخیره در دیتابیس (PostgreSQL)
            var sql = "INSERT INTO Discounts (catalog_id, amount) VALUES (@CatalogId, @Amount)";
            await _dbConnection.ExecuteAsync(sql, new { discountEvent.CatalogId, discountEvent.Amount });

            // 2. ارسال Event به RabbitMQ
            await _publishEndpoint.Publish(discountEvent);

            return Ok(new { Message = "Discount created and event published!" });
        }
    }
}