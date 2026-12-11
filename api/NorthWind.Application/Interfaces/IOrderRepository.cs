using NorthWind.Domain.Entities;

namespace NorthWind.Application.Interfaces;

public interface IOrderRepository
{
    Task<IReadOnlyList<Order>> GetByCustomerIdAsync(
        string customerId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Order>> GetByEmployeeIdAsync(
        int employeeId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Order>> GetByDateRangeAsync(
        DateTime startDateInclusive,
        DateTime endDateExclusive,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Order>> GetByShipCountryAsync(
        string shipCountry,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Order>> GetByShipperIdAsync(
        int shipperId,
        CancellationToken cancellationToken = default);
}
