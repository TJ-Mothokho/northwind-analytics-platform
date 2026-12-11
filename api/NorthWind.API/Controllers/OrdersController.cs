using Microsoft.AspNetCore.Mvc;
using NorthWind.Application.DTOs;
using NorthWind.Application.DTOs.Orders;
using NorthWind.Application.Interfaces.Services;

namespace NorthWind.API.Controllers;

[ApiController]
[Route("api/orders")]
public sealed class OrdersController(IOrderService orderService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OrderReadDto>>> GetOrders(
        CancellationToken cancellationToken)
        => Ok(await orderService.GetAllAsync(cancellationToken));

    [HttpGet("{orderId:int}")]
    public async Task<ActionResult<OrderReadDto>> GetOrderById(
        [FromRoute] int orderId,
        CancellationToken cancellationToken)
        => Ok(await orderService.GetByIdAsync(orderId, cancellationToken));

    [HttpGet("by-date-range")]
    public async Task<ActionResult<IReadOnlyList<OrderReadDto>>> GetOrdersByDateRange(
        [FromQuery] DateTime startDateInclusive,
        [FromQuery] DateTime endDateExclusive,
        CancellationToken cancellationToken)
    {
        var range = new DateRangeDto(startDateInclusive, endDateExclusive);
        return Ok(await orderService.GetByDateRangeAsync(range, cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<OrderReadDto>> CreateOrder(
        [FromBody] CreateOrderDto dto,
        CancellationToken cancellationToken)
    {
        var created = await orderService.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetOrderById), new { orderId = created.Id }, created);
    }

    [HttpPut("{orderId:int}")]
    public async Task<ActionResult<OrderReadDto>> UpdateOrder(
        [FromRoute] int orderId,
        [FromBody] UpdateOrderDto dto,
        CancellationToken cancellationToken)
        => Ok(await orderService.UpdateAsync(orderId, dto, cancellationToken));

    [HttpDelete("{orderId:int}")]
    public async Task<IActionResult> DeleteOrder(
        [FromRoute] int orderId,
        CancellationToken cancellationToken)
    {
        await orderService.DeleteAsync(orderId, cancellationToken);
        return NoContent();
    }
}
