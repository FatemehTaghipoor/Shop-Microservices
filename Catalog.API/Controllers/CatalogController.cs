using Catalog.API.Application.Commands.CreateCatalog;
using Catalog.API.Application.Commands.DeleteCatalog;
using Catalog.API.Application.Commands.UpdateCatalog;
using Catalog.API.Application.Queries;
using Catalog.API.Application.Queries.GetCatalogItems;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Catalog.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("fixed")]
public class CatalogController : ControllerBase
{
    private readonly IMediator _mediator;

    public CatalogController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var items = await _mediator.Send(new GetCatalogItemsQuery(), ct);
        return Ok(items);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCatalogCommand command, CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCatalogCommand command, CancellationToken ct)
    {
        if (id != command.Id) return BadRequest("Id mismatch");
        await _mediator.Send(command, ct);
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteCatalogCommand(id), ct);
        return Ok();
    }
}