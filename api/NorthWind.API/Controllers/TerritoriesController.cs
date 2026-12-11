using Microsoft.AspNetCore.Mvc;
using NorthWind.Application.DTOs.Supporting;
using NorthWind.Application.Interfaces.Services;

namespace NorthWind.API.Controllers;

[ApiController]
[Route("api/territories")]
public sealed class TerritoriesController(ICatalogService catalogService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TerritoryReadDto>>> GetTerritories(
        CancellationToken cancellationToken)
        => Ok(await catalogService.GetTerritoriesAsync(cancellationToken));
}
