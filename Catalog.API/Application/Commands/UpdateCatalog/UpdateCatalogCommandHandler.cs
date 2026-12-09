using Catalog.API.Domain.AggregatesModel.CatalogAggregate;
using Catalog.API.Domain.Exceptions;
using Catalog.API.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Application.Commands.UpdateCatalog
{
    public class UpdateCatalogCommandHandler : IRequestHandler<UpdateCatalogCommand, bool>
    {
        private readonly CatalogContext _context;

        public UpdateCatalogCommandHandler(CatalogContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(UpdateCatalogCommand request, CancellationToken cancellationToken)
        {
            var catalogItem = await _context.CatalogItems
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (catalogItem == null)
            {
                throw new CatalogDomainException("Product not found.");
            }

            catalogItem.UpdatePrice(request.NewPrice);

            if (request.StockToAdd > 0)
            {
                catalogItem.AddStock(request.StockToAdd);
            }
            else if (request.StockToAdd < 0)
            {
                catalogItem.RemoveStock(Math.Abs(request.StockToAdd));
            }

            var result = await _context.SaveChangesAsync(cancellationToken);
            return result > 0;
        }
    }
}