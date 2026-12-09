using MediatR;

namespace Catalog.API.Application.Queries.GetCatalogItems
{
    public class GetCatalogItemsQuery : IRequest<List<CatalogItemDto>>
    {
    }
    public class CatalogItemDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int AvailableStock { get; set; }
        public double DiscountAmount { get; set; }
    }
}