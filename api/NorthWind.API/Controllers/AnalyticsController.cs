using Microsoft.AspNetCore.Mvc;
using NorthWind.Application.DTOs;
using NorthWind.Application.DTOs.Analytics;
using NorthWind.Application.Interfaces.Services;

namespace NorthWind.API.Controllers;

[ApiController]
[Route("api/analytics")]
public sealed class AnalyticsController(IAnalyticsService analyticsService) : ControllerBase
{
    [HttpGet("sales/summary")]
    public async Task<ActionResult<SalesSummaryDto>> GetSalesSummary(
        [FromQuery] DateTime startDateInclusive,
        [FromQuery] DateTime endDateExclusive,
        CancellationToken cancellationToken)
        => Ok(await analyticsService.GetSalesSummaryAsync(
            new DateRangeDto(startDateInclusive, endDateExclusive),
            cancellationToken));

    [HttpGet("sales/monthly")]
    public async Task<ActionResult<IReadOnlyList<MonthlySalesDto>>> GetMonthlySales(
        [FromQuery] DateTime startDateInclusive,
        [FromQuery] DateTime endDateExclusive,
        CancellationToken cancellationToken)
        => Ok(await analyticsService.GetMonthlySalesAsync(
            new DateRangeDto(startDateInclusive, endDateExclusive),
            cancellationToken));

    [HttpGet("sales/by-employee")]
    public async Task<ActionResult<IReadOnlyList<EmployeeSalesDto>>> GetSalesByEmployee(
        [FromQuery] DateTime startDateInclusive,
        [FromQuery] DateTime endDateExclusive,
        CancellationToken cancellationToken)
        => Ok(await analyticsService.GetSalesByEmployeeAsync(
            new DateRangeDto(startDateInclusive, endDateExclusive),
            cancellationToken));

    [HttpGet("sales/by-country")]
    public async Task<ActionResult<IReadOnlyList<CountrySalesDto>>> GetSalesByCountry(
        [FromQuery] DateTime startDateInclusive,
        [FromQuery] DateTime endDateExclusive,
        CancellationToken cancellationToken)
        => Ok(await analyticsService.GetSalesByCountryAsync(
            new DateRangeDto(startDateInclusive, endDateExclusive),
            cancellationToken));

    [HttpGet("sales/by-category")]
    public async Task<ActionResult<IReadOnlyList<CategorySalesDto>>> GetSalesByCategory(
        [FromQuery] DateTime startDateInclusive,
        [FromQuery] DateTime endDateExclusive,
        CancellationToken cancellationToken)
        => Ok(await analyticsService.GetSalesByCategoryAsync(
            new DateRangeDto(startDateInclusive, endDateExclusive),
            cancellationToken));

    [HttpGet("sales/top-products")]
    public async Task<ActionResult<IReadOnlyList<TopProductDto>>> GetTopSellingProducts(
        [FromQuery] DateTime startDateInclusive,
        [FromQuery] DateTime endDateExclusive,
        [FromQuery] int top = 10,
        CancellationToken cancellationToken = default)
        => Ok(await analyticsService.GetTopProductsAsync(
            new DateRangeDto(startDateInclusive, endDateExclusive),
            top,
            cancellationToken));

    [HttpGet("inventory/low-stock")]
    public async Task<ActionResult<IReadOnlyList<LowStockDto>>> GetLowStockSummary(
        CancellationToken cancellationToken)
        => Ok(await analyticsService.GetLowStockAsync(cancellationToken));
}
