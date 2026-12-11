using NorthWind.Application.Interfaces;
using NorthWind.Domain.Entities;

namespace NorthWind.Infrastructure.Repositories;

public sealed class ProductRepository : IProductRepository
{
    private readonly StoredProcedureExecutor _executor;

    public ProductRepository(IDbConnectionFactory connectionFactory)
    {
        _executor = new StoredProcedureExecutor(connectionFactory);
    }

    public Task<IReadOnlyList<Product>> GetByCategoryIdAsync(
        int categoryId,
        CancellationToken cancellationToken = default)
    {
        return _executor.QueryAsync<Product>(
            "dbo.SP_GetProductsByCategoryId",
            new { CategoryId = categoryId },
            cancellationToken);
    }

    public Task<IReadOnlyList<Product>> GetBySupplierIdAsync(
        int supplierId,
        CancellationToken cancellationToken = default)
    {
        return _executor.QueryAsync<Product>(
            "dbo.SP_GetProductsBySupplierId",
            new { SupplierId = supplierId },
            cancellationToken);
    }

    public Task<IReadOnlyList<Product>> GetDiscontinuedAsync(
        CancellationToken cancellationToken = default)
    {
        return _executor.QueryAsync<Product>(
            "dbo.SP_GetProductsDiscontinued",
            parameters: null,
            cancellationToken);
    }

    public Task<IReadOnlyList<Product>> GetActiveAsync(
        CancellationToken cancellationToken = default)
    {
        return _executor.QueryAsync<Product>(
            "dbo.SP_GetProductsActive",
            parameters: null,
            cancellationToken);
    }

    public Task<IReadOnlyList<Product>> GetLowStockAsync(
        CancellationToken cancellationToken = default)
    {
        return _executor.QueryAsync<Product>(
            "dbo.SP_GetProductsLowStock",
            parameters: null,
            cancellationToken);
    }
}
