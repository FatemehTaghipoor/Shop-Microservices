using Catalog.API.Domain.Exceptions;
using Catalog.API.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Application.Commands.DeleteCatalog
{
    public class DeleteCatalogCommandHandler : IRequestHandler<DeleteCatalogCommand, bool>
    {
        private readonly CatalogContext _context;

        public DeleteCatalogCommandHandler(CatalogContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(DeleteCatalogCommand request, CancellationToken cancellationToken)
        {
            var catalogItem = await _context.CatalogItems
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (catalogItem == null)
            {
                throw new CatalogDomainException("Product not found.");
            }

            _context.CatalogItems.Remove(catalogItem);
            var result = await _context.SaveChangesAsync(cancellationToken);

            return result > 0;
        }
    }
}