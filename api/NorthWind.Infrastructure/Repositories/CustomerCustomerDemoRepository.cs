using NorthWind.Application.Interfaces;
using NorthWind.Domain.Entities;

namespace NorthWind.Infrastructure.Repositories;

public sealed class CustomerCustomerDemoRepository : ICustomerCustomerDemoRepository
{
    private readonly StoredProcedureExecutor _executor;

    public CustomerCustomerDemoRepository(IDbConnectionFactory connectionFactory)
    {
        _executor = new StoredProcedureExecutor(connectionFactory);
    }

    public Task<CustomerCustomerDemo?> GetByKeyAsync(
        string customerId,
        string customerTypeId,
        CancellationToken cancellationToken = default)
    {
        return _executor.QuerySingleOrDefaultAsync<CustomerCustomerDemo>(
            "dbo.SP_GetCustomerCustomerDemosById",
            new { CustomerId = customerId, CustomerTypeId = customerTypeId },
            cancellationToken);
    }

    public Task<IReadOnlyList<CustomerCustomerDemo>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return _executor.QueryAsync<CustomerCustomerDemo>(
            "dbo.SP_GetAllCustomerCustomerDemos",
            parameters: null,
            cancellationToken);
    }

    public Task AddAsync(
        CustomerCustomerDemo customerCustomerDemo,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(customerCustomerDemo);

        return _executor.ExecuteAsync(
            "dbo.SP_AddCustomerCustomerDemos",
            new { customerCustomerDemo.CustomerId, customerCustomerDemo.CustomerTypeId },
            cancellationToken);
    }

    public Task<bool> DeleteAsync(
        string customerId,
        string customerTypeId,
        CancellationToken cancellationToken = default)
    {
        return _executor.ExecuteForChangesAsync(
            "dbo.SP_DeleteCustomerCustomerDemos",
            new { CustomerId = customerId, CustomerTypeId = customerTypeId },
            cancellationToken);
    }
}
