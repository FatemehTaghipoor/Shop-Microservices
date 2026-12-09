using Catalog.API.Infrastructure;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.EventHandlers
{
    // کلاس Event (باید دقیقاً با کلاس Discount.API یکی باشد)
    public class DiscountCreatedEvent
    {
        public int CatalogId { get; set; }
        public double Amount { get; set; }
    }

    public class DiscountCreatedConsumer : IConsumer<DiscountCreatedEvent>
    {
        private readonly CatalogContext _context;
        private readonly ILogger<DiscountCreatedConsumer> _logger;

        public DiscountCreatedConsumer(CatalogContext context, ILogger<DiscountCreatedConsumer> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<DiscountCreatedEvent> context)
        {
            var message = context.Message;
            _logger.LogInformation($"Received Discount Event for CatalogId: {message.CatalogId}, Amount: {message.Amount}");

            // اینجا می‌توانید منطق آپدیت قیمت را اضافه کنید
            await Task.CompletedTask;
        }
    }
}