using NorthWind.Application.Authorization;
using NorthWind.Application.DTOs;
using NorthWind.Application.DTOs.Analytics;
using NorthWind.Application.Exceptions;
using NorthWind.Application.Interfaces;
using NorthWind.Application.Interfaces.Services;
using NorthWind.Domain.Entities;

namespace NorthWind.Application.Services;

public sealed class AnalyticsService : IAnalyticsService
{
    private readonly IOrderRepository _orderQueries;
    private readonly IOrderDetailRepository _orderDetails;
    private readonly IRepository<Product, int> _products;
    private readonly IRepository<Category, int> _categories;
    private readonly IEmployeeRepository _employees;
    private readonly ICurrentUserContext _currentUser;
    private readonly PermissionPolicy _permissions;

    public AnalyticsService(
        IOrderRepository orderQueries,
        IOrderDetailRepository orderDetails,
        IRepository<Product, int> products,
        IRepository<Category, int> categories,
        IEmployeeRepository employees,
        ICurrentUserContext currentUser,
        PermissionPolicy permissions)
    {
        _orderQueries = orderQueries;
        _orderDetails = orderDetails;
        _products = products;
        _categories = categories;
        _employees = employees;
        _currentUser = currentUser;
        _permissions = permissions;
    }

    public async Task<SalesSummaryDto> GetSalesSummaryAsync(DateRangeDto range, CancellationToken cancellationToken = default)
    {
        var orders = await GetScopedOrdersAsync(range, cancellationToken);
        var revenues = await GetRevenueByOrderAsync(orders, cancellationToken);
        var revenue = revenues.Values.Sum();
        return new SalesSummaryDto(
            orders.Count,
            revenue,
            orders.Count == 0 ? null : revenue / orders.Count,
            orders.Where(x => x.OrderDate.HasValue).Select(x => x.OrderDate!.Value).DefaultIfEmpty().Min(),
            orders.Where(x => x.OrderDate.HasValue).Select(x => x.OrderDate!.Value).DefaultIfEmpty().Max());
    }

    public async Task<IReadOnlyList<MonthlySalesDto>> GetMonthlySalesAsync(DateRangeDto range, CancellationToken cancellationToken = default)
    {
        var orders = await GetScopedOrdersAsync(range, cancellationToken);
        var revenues = await GetRevenueByOrderAsync(orders, cancellationToken);
        var groups = orders
            .Where(x => x.OrderDate.HasValue)
            .GroupBy(x => new { x.OrderDate!.Value.Year, x.OrderDate.Value.Month })
            .Select(x => new MonthlySalesDto(
                x.Key.Year,
                x.Key.Month,
                x.Count(),
                x.Sum(order => revenues.GetValueOrDefault(order.Id))))
            .OrderBy(x => x.Year).ThenBy(x => x.Month).ToList();
        return groups;
    }

    public async Task<IReadOnlyList<EmployeeSalesDto>> GetSalesByEmployeeAsync(DateRangeDto range, CancellationToken cancellationToken = default)
    {
        RequireAnalyticsRead();
        var orders = await GetScopedOrdersAsync(range, cancellationToken);
        var revenues = await GetRevenueByOrderAsync(orders, cancellationToken);
        return orders.Where(x => x.EmployeeId.HasValue)
            .GroupBy(x => x.EmployeeId!.Value)
            .Select(x => new EmployeeSalesDto(x.Key, x.Count(), x.Sum(o => revenues.GetValueOrDefault(o.Id))))
            .OrderByDescending(x => x.Revenue).ToList();
    }

    public async Task<IReadOnlyList<CountrySalesDto>> GetSalesByCountryAsync(DateRangeDto range, CancellationToken cancellationToken = default)
    {
        var orders = await GetScopedOrdersAsync(range, cancellationToken);
        var revenues = await GetRevenueByOrderAsync(orders, cancellationToken);
        return orders.Where(x => !string.IsNullOrWhiteSpace(x.ShipCountry))
            .GroupBy(x => x.ShipCountry!)
            .Select(x => new CountrySalesDto(x.Key, x.Count(), x.Sum(o => revenues.GetValueOrDefault(o.Id))))
            .OrderByDescending(x => x.Revenue).ToList();
    }

    public async Task<IReadOnlyList<CategorySalesDto>> GetSalesByCategoryAsync(DateRangeDto range, CancellationToken cancellationToken = default)
    {
        RequireAnalyticsRead();
        var orders = await GetScopedOrdersAsync(range, cancellationToken);
        var productCache = (await _products.GetAllAsync(cancellationToken)).ToDictionary(x => x.Id);
        var categoryCache = (await _categories.GetAllAsync(cancellationToken)).ToDictionary(x => x.Id);
        var totals = new Dictionary<int, decimal>();
        foreach (var order in orders)
        {
            foreach (var detail in await _orderDetails.GetByOrderIdAsync(order.Id, cancellationToken))
            {
                if (productCache.TryGetValue(detail.ProductId, out var product) && product.CategoryId.HasValue)
                {
                    var revenue = (decimal)detail.Quantity * detail.UnitPrice * (1m - (decimal)detail.Discount);
                    totals[product.CategoryId.Value] = totals.GetValueOrDefault(product.CategoryId.Value) + revenue;
                }
            }
        }
        return totals
            .Select(x => new CategorySalesDto(
                x.Key,
                categoryCache.TryGetValue(x.Key, out var category) ? category.CategoryName : $"Category {x.Key}",
                x.Value))
            .OrderByDescending(x => x.Revenue).ToList();
    }

    public async Task<IReadOnlyList<TopProductDto>> GetTopProductsAsync(DateRangeDto range, int top = 10, CancellationToken cancellationToken = default)
    {
        RequireAnalyticsRead();
        if (top <= 0)
            throw new Application.Exceptions.InvalidOperationException("Top must be greater than zero.");
        var orders = await GetScopedOrdersAsync(range, cancellationToken);
        var orderIds = orders.Select(x => x.Id).ToHashSet();
        var products = (await _products.GetAllAsync(cancellationToken)).ToDictionary(x => x.Id);
        var allDetails = await _orderDetails.GetAllAsync(cancellationToken);
        var result = allDetails.Where(x => orderIds.Contains(x.OrderId))
            .GroupBy(x => x.ProductId)
            .Select(x =>
            {
                var quantity = x.Sum(d => (int)d.Quantity);
                var revenue = x.Sum(d => (decimal)d.Quantity * d.UnitPrice * (1m - (decimal)d.Discount));
                return new TopProductDto(
                    x.Key,
                    products.TryGetValue(x.Key, out var product) ? product.ProductName : $"Product {x.Key}",
                    revenue,
                    quantity);
            })
            .OrderByDescending(x => x.Revenue).Take(top).ToList();
        return result;
    }

    public async Task<IReadOnlyList<LowStockDto>> GetLowStockAsync(CancellationToken cancellationToken = default)
    {
        var role = _currentUser.Role;
        if (role is not NorthwindRole.InventoryPurchasingCoordinator
            and not NorthwindRole.Admin
            and not NorthwindRole.Leadership
            and not NorthwindRole.DataAnalyst)
            throw new ForbiddenException("The current role cannot view inventory analytics.");
        var products = await _products.GetAllAsync(cancellationToken);
        return products
            .Where(x => !x.Discontinued && x.UnitsInStock.HasValue && x.ReorderLevel.HasValue &&
                        x.UnitsInStock.Value <= x.ReorderLevel.Value)
            .Select(x => new LowStockDto(x.Id, x.ProductName, x.UnitsInStock!.Value, x.ReorderLevel!.Value))
            .OrderBy(x => x.UnitsInStock).ToList();
    }

    private async Task<IReadOnlyList<Order>> GetScopedOrdersAsync(DateRangeDto range, CancellationToken cancellationToken)
    {
        RequireAnalyticsRead();
        if (range.StartDateInclusive >= range.EndDateExclusive)
            throw new Application.Exceptions.InvalidOperationException("The date range end must be later than the start.");
        var orders = await _orderQueries.GetByDateRangeAsync(
            range.StartDateInclusive,
            range.EndDateExclusive,
            cancellationToken);

        var role = _currentUser.Role;
        if (role is NorthwindRole.Leadership or NorthwindRole.DataAnalyst or NorthwindRole.Admin
            or NorthwindRole.FulfillmentLogisticsCoordinator)
            return orders;

        if (!_currentUser.EmployeeId.HasValue)
            throw new ForbiddenException("A simulated employee ID is required for employee-scoped analytics.");
        var employeeId = _currentUser.EmployeeId.Value;
        if (role is NorthwindRole.SalesRep)
            return orders.Where(x => x.EmployeeId == employeeId).ToList();
        if (role is NorthwindRole.SalesManager)
        {
            var subordinates = await _employees.GetSubordinatesAsync(employeeId, cancellationToken);
            var ids = subordinates.Select(x => x.Id).Append(employeeId).ToHashSet();
            return orders.Where(x => x.EmployeeId.HasValue && ids.Contains(x.EmployeeId.Value)).ToList();
        }
        return [];
    }

    private async Task<Dictionary<int, decimal>> GetRevenueByOrderAsync(
        IReadOnlyList<Order> orders,
        CancellationToken cancellationToken)
    {
        var result = new Dictionary<int, decimal>();
        foreach (var order in orders)
        {
            decimal revenue = 0m;
            foreach (var detail in await _orderDetails.GetByOrderIdAsync(order.Id, cancellationToken))
                revenue += (decimal)detail.Quantity * detail.UnitPrice * (1m - (decimal)detail.Discount);
            result[order.Id] = revenue;
        }
        return result;
    }

    private void RequireAnalyticsRead()
    {
        if (_currentUser.Role is NorthwindRole.SalesRep
            or NorthwindRole.SalesManager
            or NorthwindRole.Leadership
            or NorthwindRole.DataAnalyst
            or NorthwindRole.Admin
            or NorthwindRole.FulfillmentLogisticsCoordinator)
            return;
        throw new ForbiddenException("The current role cannot access analytics.");
    }
}
