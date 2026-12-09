using MediatR;

namespace Catalog.API.Application.Commands.UpdateCatalog
{
    public class UpdateCatalogCommand : IRequest<bool>
    {
        public int Id { get; set; }
        public decimal NewPrice { get; set; }
        public int StockToAdd { get; set; } 

        public UpdateCatalogCommand(int id, decimal newPrice, int stockToAdd)
        {
            Id = id;
            NewPrice = newPrice;
            StockToAdd = stockToAdd;
        }
    }
}