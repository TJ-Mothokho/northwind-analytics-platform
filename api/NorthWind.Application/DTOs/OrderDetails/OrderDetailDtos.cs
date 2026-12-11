namespace NorthWind.Application.DTOs.OrderDetails;

public sealed record OrderDetailReadDto(
    int OrderId,
    int ProductId,
    decimal UnitPrice,
    short Quantity,
    float Discount);

public sealed record UpsertOrderDetailDto(
    int OrderId,
    int ProductId,
    decimal UnitPrice,
    short Quantity,
    float Discount);
