using NorthWind.Domain.Entities;

namespace NorthWind.Application.Interfaces;

public interface ICustomerCustomerDemoRepository
{
    Task<CustomerCustomerDemo?> GetByKeyAsync(
        string customerId,
        string customerTypeId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CustomerCustomerDemo>> GetAllAsync(CancellationToken cancellationToken = default);

    Task AddAsync(
        CustomerCustomerDemo customerCustomerDemo,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        string customerId,
        string customerTypeId,
        CancellationToken cancellationToken = default);
}
