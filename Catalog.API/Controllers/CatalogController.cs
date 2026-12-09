using Catalog.API.Application.Commands.CreateCatalog;
using Catalog.API.Application.Commands.DeleteCatalog;
using Catalog.API.Application.Commands.UpdateCatalog;
using Catalog.API.Application.Queries.GetCatalogItems;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Catalog.API.Controllers
{
    [ApiKey]
    [Route("api/[controller]")]
    [ApiController]
    public class CatalogController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CatalogController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCatalogCommand command)
        {
            var result = await _mediator.Send(command);

            if (result)
            {
                return Ok(new { Message = "Product created successfully!" });
            }

            return BadRequest("Failed to create product.");
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetCatalogItemsQuery());
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCatalogCommand command)
        {
            if (id != command.Id)
            {
                return BadRequest("Id mismatch in URL and Body");
            }

            var result = await _mediator.Send(command);

            if (result) return Ok(new { Message = "Product updated successfully!" });
            return BadRequest("Failed to update product.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var command = new DeleteCatalogCommand(id);
            var result = await _mediator.Send(command);

            if (result) return Ok(new { Message = "Product deleted successfully!" });
            return BadRequest("Failed to delete product.");
        }
    }
}