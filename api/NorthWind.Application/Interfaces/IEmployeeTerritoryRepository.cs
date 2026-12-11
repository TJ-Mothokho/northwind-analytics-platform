using NorthWind.Domain.Entities;

namespace NorthWind.Application.Interfaces;

public interface IEmployeeTerritoryRepository
{
    Task<EmployeeTerritory?> GetByKeyAsync(
        int employeeId,
        string territoryId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EmployeeTerritory>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EmployeeTerritory>> GetByEmployeeIdAsync(
        int employeeId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EmployeeTerritory>> GetByTerritoryIdAsync(
        string territoryId,
        CancellationToken cancellationToken = default);

    Task AddAsync(EmployeeTerritory employeeTerritory, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        int employeeId,
        string territoryId,
        CancellationToken cancellationToken = default);
}
