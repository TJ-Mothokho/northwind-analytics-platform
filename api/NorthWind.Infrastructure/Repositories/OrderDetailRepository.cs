using NorthWind.Application.Interfaces;
using NorthWind.Domain.Entities;

namespace NorthWind.Infrastructure.Repositories;

public sealed class OrderDetailRepository : IOrderDetailRepository
{
    private readonly StoredProcedureExecutor _executor;

    public OrderDetailRepository(IDbConnectionFactory connectionFactory)
    {
        _executor = new StoredProcedureExecutor(connectionFactory);
    }

    public Task<OrderDetail?> GetByKeyAsync(
        int orderId,
        int productId,
        CancellationToken cancellationToken = default)
    {
        return _executor.QuerySingleOrDefaultAsync<OrderDetail>(
            "dbo.SP_GetOrderDetailsById",
            new { OrderId = orderId, ProductId = productId },
            cancellationToken);
    }

    public Task<IReadOnlyList<OrderDetail>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return _executor.QueryAsync<OrderDetail>(
            "dbo.SP_GetAllOrderDetails",
            parameters: null,
            cancellationToken);
    }

    public Task<IReadOnlyList<OrderDetail>> GetByOrderIdAsync(
        int orderId,
        CancellationToken cancellationToken = default)
    {
        return _executor.QueryAsync<OrderDetail>(
            "dbo.SP_GetOrderDetailsByOrderId",
            new { OrderId = orderId },
            cancellationToken);
    }

    public Task<IReadOnlyList<OrderDetail>> GetByProductIdAsync(
        int productId,
        CancellationToken cancellationToken = default)
    {
        return _executor.QueryAsync<OrderDetail>(
            "dbo.SP_GetOrderDetailsByProductId",
            new { ProductId = productId },
            cancellationToken);
    }

    public Task AddAsync(OrderDetail orderDetail, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(orderDetail);

        return _executor.ExecuteAsync(
            "dbo.SP_AddOrderDetails",
            new
            {
                orderDetail.OrderId,
                orderDetail.ProductId,
                orderDetail.UnitPrice,
                orderDetail.Quantity,
                orderDetail.Discount,
            },
            cancellationToken);
    }

    public Task<bool> UpdateAsync(OrderDetail orderDetail, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(orderDetail);

        return _executor.ExecuteForChangesAsync(
            "dbo.SP_UpdateOrderDetails",
            new
            {
                orderDetail.OrderId,
                orderDetail.ProductId,
                orderDetail.UnitPrice,
                orderDetail.Quantity,
                orderDetail.Discount,
            },
            cancellationToken);
    }

    public Task<bool> DeleteAsync(
        int orderId,
        int productId,
        CancellationToken cancellationToken = default)
    {
        return _executor.ExecuteForChangesAsync(
            "dbo.SP_DeleteOrderDetails",
            new { OrderId = orderId, ProductId = productId },
            cancellationToken);
    }
}
