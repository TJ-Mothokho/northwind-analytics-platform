using Microsoft.AspNetCore.Mvc;
using NorthWind.Application.DTOs.OrderDetails;
using NorthWind.Application.Interfaces.Services;

namespace NorthWind.API.Controllers;

[ApiController]
[Route("api/order-details")]
public sealed class OrderDetailsController(IOrderService orderService) : ControllerBase
{
    [HttpGet("by-order/{orderId:int}")]
    public async Task<ActionResult<IReadOnlyList<OrderDetailReadDto>>> GetOrderDetailsByOrderId(
        [FromRoute] int orderId,
        CancellationToken cancellationToken)
        => Ok(await orderService.GetDetailsAsync(orderId, cancellationToken));

    [HttpGet("{orderId:int}/{productId:int}")]
    public async Task<ActionResult<OrderDetailReadDto>> GetOrderDetail(
        [FromRoute] int orderId,
        [FromRoute] int productId,
        CancellationToken cancellationToken)
    {
        var details = await orderService.GetDetailsAsync(orderId, cancellationToken);
        var detail = details.FirstOrDefault(x => x.ProductId == productId);
        return detail is null ? NotFound() : Ok(detail);
    }

    [HttpPost]
    public async Task<ActionResult<OrderDetailReadDto>> AddOrderDetail(
        [FromBody] UpsertOrderDetailDto dto,
        CancellationToken cancellationToken)
    {
        var created = await orderService.AddDetailAsync(dto, cancellationToken);
        return CreatedAtAction(
            nameof(GetOrderDetail),
            new { orderId = created.OrderId, productId = created.ProductId },
            created);
    }

    [HttpPut("{orderId:int}/{productId:int}")]
    public async Task<ActionResult<OrderDetailReadDto>> UpdateOrderDetail(
        [FromRoute] int orderId,
        [FromRoute] int productId,
        [FromBody] UpsertOrderDetailDto dto,
        CancellationToken cancellationToken)
    {
        if (dto.OrderId != orderId || dto.ProductId != productId)
            throw new NorthWind.Application.Exceptions.InvalidRequestException(
                "The route composite key must match the request body.");
        return Ok(await orderService.UpdateDetailAsync(dto, cancellationToken));
    }

    [HttpDelete("{orderId:int}/{productId:int}")]
    public async Task<IActionResult> DeleteOrderDetail(
        [FromRoute] int orderId,
        [FromRoute] int productId,
        CancellationToken cancellationToken)
    {
        await orderService.DeleteDetailAsync(orderId, productId, cancellationToken);
        return NoContent();
    }
}
