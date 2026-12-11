using Microsoft.AspNetCore.Mvc;
using NorthWind.Application.DTOs.Supporting;
using NorthWind.Application.Interfaces.Services;

namespace NorthWind.API.Controllers;

[ApiController]
[Route("api/shippers")]
public sealed class ShippersController(ICatalogService catalogService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ShipperReadDto>>> GetShippers(
        CancellationToken cancellationToken)
        => Ok(await catalogService.GetShippersAsync(cancellationToken));
}
