using MediatR;

namespace Catalog.API.Application.Commands.DeleteCatalog
{
    public class DeleteCatalogCommand : IRequest<bool>
    {
        public int Id { get; set; }

        public DeleteCatalogCommand(int id)
        {
            Id = id;
        }
    }
}