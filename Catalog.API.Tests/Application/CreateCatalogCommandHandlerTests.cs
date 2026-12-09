using Catalog.API.Application.Commands.CreateCatalog;
using Catalog.API.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Tests.Application
{
    public class CreateCatalogCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ValidCommand_ShouldSaveToDatabaseAndReturnTrue()
        {
            // Arrange
            // 1. تنظیمات دیتابیس در حافظه
            var options = new DbContextOptionsBuilder<CatalogContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // اسم یکتا برای هر تست
                .Options;

            // 2. ساخت دیتابیس شبیه‌سازی‌شده
            using var context = new CatalogContext(options);

            // 3. ساخت Command
            var command = new CreateCatalogCommand("Test Product", "Description", 100m, 10);
            var handler = new CreateCatalogCommandHandler(context);

            // Act (اجرا)
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert (بررسی)
            Assert.True(result); // بررسی موفقیت‌آمیز بودن
            var savedItem = await context.CatalogItems.FirstOrDefaultAsync(); // بررسی ذخیره شدن
            Assert.NotNull(savedItem);
            Assert.Equal("Test Product", savedItem.Name);
        }
    }
}