using Microsoft.AspNetCore.Mvc;
using NorthWind.Application.DTOs.Supporting;
using NorthWind.Application.Interfaces.Services;

namespace NorthWind.API.Controllers;

[ApiController]
[Route("api/employees")]
public sealed class EmployeesController(ICatalogService catalogService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<EmployeeReadDto>>> GetEmployees(
        CancellationToken cancellationToken)
        => Ok(await catalogService.GetEmployeesAsync(cancellationToken));
}
