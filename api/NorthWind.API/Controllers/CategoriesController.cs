using Microsoft.AspNetCore.Mvc;
using NorthWind.Application.DTOs.Supporting;
using NorthWind.Application.Interfaces.Services;

namespace NorthWind.API.Controllers;

[ApiController]
[Route("api/categories")]
public sealed class CategoriesController(ICatalogService catalogService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CategoryReadDto>>> GetCategories(
        CancellationToken cancellationToken)
        => Ok(await catalogService.GetCategoriesAsync(cancellationToken));

    [HttpPost]
    public async Task<ActionResult<CategoryReadDto>> CreateCategory(
        [FromBody] CreateCategoryDto dto,
        CancellationToken cancellationToken)
    {
        var created = await catalogService.CreateCategoryAsync(dto, cancellationToken);
        return Created($"/api/categories/{created.Id}", created);
    }

    [HttpPut("{categoryId:int}")]
    public async Task<ActionResult<CategoryReadDto>> UpdateCategory(
        [FromRoute] int categoryId,
        [FromBody] UpdateCategoryDto dto,
        CancellationToken cancellationToken)
        => Ok(await catalogService.UpdateCategoryAsync(categoryId, dto, cancellationToken));

    [HttpDelete("{categoryId:int}")]
    public async Task<IActionResult> DeleteCategory(
        [FromRoute] int categoryId,
        CancellationToken cancellationToken)
    {
        await catalogService.DeleteCategoryAsync(categoryId, cancellationToken);
        return NoContent();
    }
}
