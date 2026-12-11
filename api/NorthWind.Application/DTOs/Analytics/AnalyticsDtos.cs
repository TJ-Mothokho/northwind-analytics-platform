namespace NorthWind.Application.DTOs.Analytics;

public sealed record SalesSummaryDto(
    int OrderCount,
    decimal Revenue,
    decimal? AverageOrderValue,
    DateTime? FirstOrderDate,
    DateTime? LastOrderDate);

public sealed record MonthlySalesDto(int Year, int Month, int OrderCount, decimal Revenue);
public sealed record EmployeeSalesDto(int EmployeeId, int OrderCount, decimal Revenue);
public sealed record CountrySalesDto(string Country, int OrderCount, decimal Revenue);
public sealed record CategorySalesDto(int CategoryId, string CategoryName, decimal Revenue);
public sealed record TopProductDto(int ProductId, string ProductName, decimal Revenue, int QuantitySold);
public sealed record LowStockDto(int ProductId, string ProductName, short UnitsInStock, short ReorderLevel);
