using MediatR;

namespace Catalog.API.Application.Commands.CreateCatalog
{
    public class CreateCatalogCommand : IRequest<bool>
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int AvailableStock { get; set; }

        public CreateCatalogCommand(string name, string description, decimal price, int availableStock)
        {
            Name = name;
            Description = description;
            Price = price;
            AvailableStock = availableStock;
        }
    }
}