using Microsoft.AspNetCore.Mvc;
using NorthWind.Application.DTOs.Supporting;
using NorthWind.Application.Interfaces.Services;

namespace NorthWind.API.Controllers;

[ApiController]
[Route("api/suppliers")]
public sealed class SuppliersController(ICatalogService catalogService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SupplierReadDto>>> GetSuppliers(
        CancellationToken cancellationToken)
        => Ok(await catalogService.GetSuppliersAsync(cancellationToken));
}
