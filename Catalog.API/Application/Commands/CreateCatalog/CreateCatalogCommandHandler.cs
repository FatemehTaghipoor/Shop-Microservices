using Catalog.API.Domain.AggregatesModel.CatalogAggregate;
using Catalog.API.Infrastructure;
using MediatR;

namespace Catalog.API.Application.Commands.CreateCatalog
{
    public class CreateCatalogCommandHandler : IRequestHandler<CreateCatalogCommand, bool>
    {
        private readonly CatalogContext _context;

        public CreateCatalogCommandHandler(CatalogContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(CreateCatalogCommand request, CancellationToken cancellationToken)
        {
            var catalogItem = new CatalogItem(
                request.Name,
                request.Description,
                request.Price,
                request.AvailableStock
            );

            _context.CatalogItems.Add(catalogItem);

            var result = await _context.SaveChangesAsync(cancellationToken);

            return result > 0;
        }
    }
}