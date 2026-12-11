using NorthWind.Domain.Entities;

namespace NorthWind.Application.Interfaces;

public interface IOrderDetailRepository
{
    Task<OrderDetail?> GetByKeyAsync(
        int orderId,
        int productId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrderDetail>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrderDetail>> GetByOrderIdAsync(
        int orderId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrderDetail>> GetByProductIdAsync(
        int productId,
        CancellationToken cancellationToken = default);

    Task AddAsync(OrderDetail orderDetail, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(OrderDetail orderDetail, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        int orderId,
        int productId,
        CancellationToken cancellationToken = default);
}
