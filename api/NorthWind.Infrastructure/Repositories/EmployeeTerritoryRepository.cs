using NorthWind.Application.Interfaces;
using NorthWind.Domain.Entities;

namespace NorthWind.Infrastructure.Repositories;

public sealed class EmployeeTerritoryRepository : IEmployeeTerritoryRepository
{
    private readonly StoredProcedureExecutor _executor;

    public EmployeeTerritoryRepository(IDbConnectionFactory connectionFactory)
    {
        _executor = new StoredProcedureExecutor(connectionFactory);
    }

    public Task<EmployeeTerritory?> GetByKeyAsync(
        int employeeId,
        string territoryId,
        CancellationToken cancellationToken = default)
    {
        return _executor.QuerySingleOrDefaultAsync<EmployeeTerritory>(
            "dbo.SP_GetEmployeeTerritoriesById",
            new { EmployeeId = employeeId, TerritoryId = territoryId },
            cancellationToken);
    }

    public Task<IReadOnlyList<EmployeeTerritory>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return _executor.QueryAsync<EmployeeTerritory>(
            "dbo.SP_GetAllEmployeeTerritories",
            parameters: null,
            cancellationToken);
    }

    public Task<IReadOnlyList<EmployeeTerritory>> GetByEmployeeIdAsync(
        int employeeId,
        CancellationToken cancellationToken = default)
    {
        return _executor.QueryAsync<EmployeeTerritory>(
            "dbo.SP_GetEmployeeTerritoriesByEmployeeId",
            new { EmployeeId = employeeId },
            cancellationToken);
    }

    public Task<IReadOnlyList<EmployeeTerritory>> GetByTerritoryIdAsync(
        string territoryId,
        CancellationToken cancellationToken = default)
    {
        return _executor.QueryAsync<EmployeeTerritory>(
            "dbo.SP_GetEmployeeTerritoriesByTerritoryId",
            new { TerritoryId = territoryId },
            cancellationToken);
    }

    public Task AddAsync(
        EmployeeTerritory employeeTerritory,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(employeeTerritory);

        return _executor.ExecuteAsync(
            "dbo.SP_AddEmployeeTerritories",
            new { employeeTerritory.EmployeeId, employeeTerritory.TerritoryId },
            cancellationToken);
    }

    public Task<bool> DeleteAsync(
        int employeeId,
        string territoryId,
        CancellationToken cancellationToken = default)
    {
        return _executor.ExecuteForChangesAsync(
            "dbo.SP_DeleteEmployeeTerritories",
            new { EmployeeId = employeeId, TerritoryId = territoryId },
            cancellationToken);
    }
}
