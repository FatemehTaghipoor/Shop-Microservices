using Catalog.API.Domain.AggregatesModel.CatalogAggregate;
using Catalog.API.Domain.Exceptions;

namespace Catalog.API.Tests.Domain
{
    public class CatalogItemTests
    {
        [Fact]
        public void CreateCatalogItem_WithNegativePrice_ShouldThrowException()
        {
            var name = "Test Product";
            var description = "Test Description";
            var price = -10m; 
            var stock = 5;


            Assert.Throws<CatalogDomainException>(() =>
                new CatalogItem(name, description, price, stock)
            );
        }

        [Fact]
        public void CreateCatalogItem_WithZeroStock_ShouldThrowException()
        {

            var name = "Test Product";
            var description = "Test Description";
            var price = 10m;
            var stock = -1; 

            Assert.Throws<CatalogDomainException>(() =>
                new CatalogItem(name, description, price, stock)
            );
        }

        [Fact]
        public void CreateCatalogItem_WithValidData_ShouldCreateSuccessfully()
        {
            var name = "Test Product";
            var description = "Test Description";
            var price = 10m;
            var stock = 5;

            var item = new CatalogItem(name, description, price, stock);

            Assert.Equal(name, item.Name);
            Assert.Equal(price, item.Price);
            Assert.Equal(stock, item.AvailableStock);
            Assert.True(item.Id == 0); 
        }
    }
}