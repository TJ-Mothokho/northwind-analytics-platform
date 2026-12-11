using NorthWind.Application.Interfaces;
using NorthWind.Domain.Entities;

namespace NorthWind.Infrastructure.Repositories;

public sealed class OrderRepository : IOrderRepository
{
    private readonly StoredProcedureExecutor _executor;

    public OrderRepository(IDbConnectionFactory connectionFactory)
    {
        _executor = new StoredProcedureExecutor(connectionFactory);
    }

    public Task<IReadOnlyList<Order>> GetByCustomerIdAsync(
        string customerId,
        CancellationToken cancellationToken = default)
    {
        return _executor.QueryAsync<Order>(
            "dbo.SP_GetOrdersByCustomerId",
            new { CustomerId = customerId },
            cancellationToken);
    }

    public Task<IReadOnlyList<Order>> GetByEmployeeIdAsync(
        int employeeId,
        CancellationToken cancellationToken = default)
    {
        return _executor.QueryAsync<Order>(
            "dbo.SP_GetOrdersByEmployeeId",
            new { EmployeeId = employeeId },
            cancellationToken);
    }

    public Task<IReadOnlyList<Order>> GetByDateRangeAsync(
        DateTime startDateInclusive,
        DateTime endDateExclusive,
        CancellationToken cancellationToken = default)
    {
        if (startDateInclusive >= endDateExclusive)
        {
            throw new ArgumentOutOfRangeException(
                nameof(endDateExclusive),
                "The exclusive end date must be later than the inclusive start date.");
        }

        return _executor.QueryAsync<Order>(
            "dbo.SP_GetOrdersByDateRange",
            new { StartDateInclusive = startDateInclusive, EndDateExclusive = endDateExclusive },
            cancellationToken);
    }

    public Task<IReadOnlyList<Order>> GetByShipCountryAsync(
        string shipCountry,
        CancellationToken cancellationToken = default)
    {
        return _executor.QueryAsync<Order>(
            "dbo.SP_GetOrdersByShipCountry",
            new { ShipCountry = shipCountry },
            cancellationToken);
    }

    public Task<IReadOnlyList<Order>> GetByShipperIdAsync(
        int shipperId,
        CancellationToken cancellationToken = default)
    {
        return _executor.QueryAsync<Order>(
            "dbo.SP_GetOrdersByShipperId",
            new { ShipperId = shipperId },
            cancellationToken);
    }
}
