using NorthWind.Application.Interfaces;
using NorthWind.Domain.Entities;

namespace NorthWind.Infrastructure.Repositories;

public sealed class EmployeeRepository : IEmployeeRepository
{
    private readonly StoredProcedureExecutor _executor;

    public EmployeeRepository(IDbConnectionFactory connectionFactory)
    {
        _executor = new StoredProcedureExecutor(connectionFactory);
    }

    public Task<IReadOnlyList<Employee>> GetSubordinatesAsync(
        int managerId,
        CancellationToken cancellationToken = default)
    {
        return _executor.QueryAsync<Employee>(
            "dbo.SP_GetEmployeesByManagerId",
            new { ManagerId = managerId },
            cancellationToken);
    }
}
