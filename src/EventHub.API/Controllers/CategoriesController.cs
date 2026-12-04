using EventHub.Application.Operations;
using EventHub.Domain.Constants;
using EventHub.Domain.Enums;
using EventHub.Infrastructure.Operations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventHub.API.Controllers;

[Route("api/categories")]
public sealed class CategoriesController(Catalogue catalogue) : OperationsController
{
    [HttpGet]
    public Task<Page<CategoryView>> List([FromQuery] PageQuery q, CancellationToken ct) => catalogue.Categories(q, ct);
    [HttpPost, Authorize(Roles = Roles.SuperAdmin)]
    [ProducesResponseType<CategoryView>(201)]
    public async Task<ActionResult<CategoryView>> Create(CategoryInput input, CancellationToken ct)
    {
        var result = await catalogue.SaveCategory(null, input, ct);
        return StatusCode(201, result);
    }
    [HttpPut("{id:guid}"), Authorize(Roles = Roles.SuperAdmin)]
    public Task<CategoryView> Edit(Guid id, CategoryInput input, CancellationToken ct) => catalogue.SaveCategory(id, input, ct);
    [HttpDelete("{id:guid}"), Authorize(Roles = Roles.SuperAdmin)]
    [ProducesResponseType(204)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await catalogue.DeleteCategory(id, ct);
        return NoContent();
    }
}
