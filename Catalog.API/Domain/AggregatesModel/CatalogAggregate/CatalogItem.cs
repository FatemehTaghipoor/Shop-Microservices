using Catalog.API.Domain.Exceptions;
using Catalog.API.Domain.SeedWork;

namespace Catalog.API.Domain.AggregatesModel.CatalogAggregate
{
    public class CatalogItem : Entity, IAggregateRoot
    {
        public string Name { get; private set; }
        public string Description { get; private set; }
        public decimal Price { get; private set; }
        public int AvailableStock { get; private set; }

        protected CatalogItem() { }

        public CatalogItem(string name, string description, decimal price, int availableStock)
        {
            if (price <= 0)
            {
                throw new CatalogDomainException("Price must be greater than zero.");
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new CatalogDomainException("Name cannot be empty.");
            }

            if (availableStock < 0)
            {
                throw new CatalogDomainException("Available stock cannot be negative.");
            }

            Name = name;
            Description = description;
            Price = price;
            AvailableStock = availableStock;
        }

        public void AddStock(int quantity)
        {
            if (quantity <= 0)
            {
                throw new CatalogDomainException("Quantity to add must be greater than zero.");
            }
            AvailableStock += quantity;
        }

        public void RemoveStock(int quantity)
        {
            if (quantity <= 0)
            {
                throw new CatalogDomainException("Quantity to remove must be greater than zero.");
            }

            if (AvailableStock - quantity < 0)
            {
                throw new CatalogDomainException("Not enough stock available.");
            }

            AvailableStock -= quantity;
        }

        public void UpdatePrice(decimal newPrice)
        {
            if (newPrice <= 0)
            {
                throw new CatalogDomainException("Price must be greater than zero.");
            }
            Price = newPrice;
        }
    }
}