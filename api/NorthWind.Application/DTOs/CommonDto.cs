namespace NorthWind.Application.DTOs;

public sealed record DateRangeDto(DateTime StartDateInclusive, DateTime EndDateExclusive);

public sealed record ProductListItemDto(
    int Id,
    string ProductName,
    int? SupplierId,
    int? CategoryId,
    string? QuantityPerUnit,
    decimal? UnitPrice,
    short? UnitsInStock,
    short? UnitsOnOrder,
    short? ReorderLevel,
    bool Discontinued);
