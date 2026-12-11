using NorthWind.Domain.Entities;

namespace NorthWind.Application.Interfaces;

public interface IEmployeeRepository
{
    Task<IReadOnlyList<Employee>> GetSubordinatesAsync(
        int managerId,
        CancellationToken cancellationToken = default);
}
