using NorthWind.Application.DTOs;
using NorthWind.Application.DTOs.Analytics;
using NorthWind.Application.DTOs.Customers;
using NorthWind.Application.DTOs.OrderDetails;
using NorthWind.Application.DTOs.Orders;
using NorthWind.Application.DTOs.Products;
using NorthWind.Application.DTOs.Supporting;

namespace NorthWind.Application.Interfaces.Services;

public interface ICustomerService
{
    Task<IReadOnlyList<CustomerReadDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<CustomerReadDto> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<CustomerReadDto> CreateAsync(CreateCustomerDto dto, CancellationToken cancellationToken = default);
    Task<CustomerReadDto> UpdateAsync(string id, UpdateCustomerDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);
}

public interface IOrderService
{
    Task<IReadOnlyList<OrderReadDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OrderReadDto>> GetByDateRangeAsync(DateRangeDto dto, CancellationToken cancellationToken = default);
    Task<OrderReadDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<OrderReadDto> CreateAsync(CreateOrderDto dto, CancellationToken cancellationToken = default);
    Task<OrderReadDto> UpdateAsync(int id, UpdateOrderDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OrderDetailReadDto>> GetDetailsAsync(int orderId, CancellationToken cancellationToken = default);
    Task<OrderDetailReadDto> AddDetailAsync(UpsertOrderDetailDto dto, CancellationToken cancellationToken = default);
    Task<OrderDetailReadDto> UpdateDetailAsync(UpsertOrderDetailDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteDetailAsync(int orderId, int productId, CancellationToken cancellationToken = default);
}

public interface IProductService
{
    Task<IReadOnlyList<ProductReadDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProductReadDto>> GetLowStockAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProductReadDto>> GetByCategoryAsync(int categoryId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProductReadDto>> GetBySupplierAsync(int supplierId, CancellationToken cancellationToken = default);
    Task<ProductReadDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ProductReadDto> CreateAsync(CreateProductDto dto, CancellationToken cancellationToken = default);
    Task<ProductReadDto> UpdateAsync(int id, UpdateProductDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public interface ICatalogService
{
    Task<IReadOnlyList<CategoryReadDto>> GetCategoriesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SupplierReadDto>> GetSuppliersAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EmployeeReadDto>> GetEmployeesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ShipperReadDto>> GetShippersAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TerritoryReadDto>> GetTerritoriesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RegionReadDto>> GetRegionsAsync(CancellationToken cancellationToken = default);
    Task<CategoryReadDto> CreateCategoryAsync(CreateCategoryDto dto, CancellationToken cancellationToken = default);
    Task<CategoryReadDto> UpdateCategoryAsync(int id, UpdateCategoryDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteCategoryAsync(int id, CancellationToken cancellationToken = default);
}

public interface IAnalyticsService
{
    Task<SalesSummaryDto> GetSalesSummaryAsync(DateRangeDto range, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MonthlySalesDto>> GetMonthlySalesAsync(DateRangeDto range, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EmployeeSalesDto>> GetSalesByEmployeeAsync(DateRangeDto range, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CountrySalesDto>> GetSalesByCountryAsync(DateRangeDto range, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CategorySalesDto>> GetSalesByCategoryAsync(DateRangeDto range, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TopProductDto>> GetTopProductsAsync(DateRangeDto range, int top = 10, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LowStockDto>> GetLowStockAsync(CancellationToken cancellationToken = default);
}
