using Catalog.API.Infrastructure;
using MediatR;

namespace Catalog.API.Application.Behaviors
{
    public class TransactionBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        private readonly CatalogContext _context;

        public TransactionBehavior(CatalogContext context)
        {
            _context = context;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            if (_context.Database.CurrentTransaction != null)
            {
                return await next();
            }

            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                var response = await next(); 
                await _context.SaveChangesAsync(cancellationToken); 
                await transaction.CommitAsync(cancellationToken); 
                return response;
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken); 
                throw;
            }
        }
    }
}