using Microsoft.AspNetCore.Mvc;
using NorthWind.Application.DTOs.Supporting;
using NorthWind.Application.Interfaces.Services;

namespace NorthWind.API.Controllers;

[ApiController]
[Route("api/regions")]
public sealed class RegionsController(ICatalogService catalogService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RegionReadDto>>> GetRegions(
        CancellationToken cancellationToken)
        => Ok(await catalogService.GetRegionsAsync(cancellationToken));
}
