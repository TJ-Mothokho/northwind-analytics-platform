using NorthWind.Domain.Entities;

namespace NorthWind.Application.Interfaces;

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetByCategoryIdAsync(
        int categoryId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Product>> GetBySupplierIdAsync(
        int supplierId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Product>> GetDiscontinuedAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Product>> GetActiveAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Product>> GetLowStockAsync(
        CancellationToken cancellationToken = default);
}
