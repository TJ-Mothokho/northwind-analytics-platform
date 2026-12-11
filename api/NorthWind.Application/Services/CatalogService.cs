using NorthWind.Application.Authorization;
using NorthWind.Application.DTOs.Supporting;
using NorthWind.Application.Exceptions;
using NorthWind.Application.Interfaces;
using NorthWind.Application.Interfaces.Services;
using NorthWind.Application.Mappings;
using NorthWind.Domain.Entities;

namespace NorthWind.Application.Services;

public sealed class CatalogService : ICatalogService
{
    private readonly IRepository<Category, int> _categories;
    private readonly IRepository<Supplier, int> _suppliers;
    private readonly IRepository<Employee, int> _employees;
    private readonly IEmployeeRepository _employeeQueries;
    private readonly IRepository<Shipper, int> _shippers;
    private readonly IRepository<Territory, string> _territories;
    private readonly IEmployeeTerritoryRepository _employeeTerritories;
    private readonly IRepository<Region, int> _regions;
    private readonly ICurrentUserContext _currentUser;
    private readonly PermissionPolicy _permissions;

    public CatalogService(
        IRepository<Category, int> categories,
        IRepository<Supplier, int> suppliers,
        IRepository<Employee, int> employees,
        IEmployeeRepository employeeQueries,
        IRepository<Shipper, int> shippers,
        IRepository<Territory, string> territories,
        IEmployeeTerritoryRepository employeeTerritories,
        IRepository<Region, int> regions,
        ICurrentUserContext currentUser,
        PermissionPolicy permissions)
    {
        _categories = categories;
        _suppliers = suppliers;
        _employees = employees;
        _employeeQueries = employeeQueries;
        _shippers = shippers;
        _territories = territories;
        _employeeTerritories = employeeTerritories;
        _regions = regions;
        _currentUser = currentUser;
        _permissions = permissions;
    }

    public async Task<IReadOnlyList<CategoryReadDto>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        _permissions.RequireRead(_permissions.Categories(_currentUser.Role));
        return (await _categories.GetAllAsync(cancellationToken)).Select(x => x.ToDto()).ToList();
    }

    public async Task<IReadOnlyList<SupplierReadDto>> GetSuppliersAsync(CancellationToken cancellationToken = default)
    {
        _permissions.RequireRead(_permissions.Suppliers(_currentUser.Role));
        return (await _suppliers.GetAllAsync(cancellationToken)).Select(x => x.ToDto()).ToList();
    }

    public async Task<IReadOnlyList<EmployeeReadDto>> GetEmployeesAsync(CancellationToken cancellationToken = default)
    {
        var permission = _permissions.Employees(_currentUser.Role);
        _permissions.RequireRead(permission);
        var all = await _employees.GetAllAsync(cancellationToken);
        if (permission is EntityPermission.Read or EntityPermission.Manage)
            return all.Select(x => x.ToDto()).ToList();
        if (!_currentUser.EmployeeId.HasValue)
            throw new ForbiddenException("A simulated employee ID is required for employee-scoped access.");
        var ids = new HashSet<int>();
        if (permission is EntityPermission.Team)
        {
            ids.Add(_currentUser.EmployeeId.Value);
            foreach (var subordinate in await _employeeQueries.GetSubordinatesAsync(_currentUser.EmployeeId.Value, cancellationToken))
                ids.Add(subordinate.Id);
        }
        else
            ids.Add(_currentUser.EmployeeId.Value);
        return all.Where(x => ids.Contains(x.Id)).Select(x => x.ToDto()).ToList();
    }

    public async Task<IReadOnlyList<ShipperReadDto>> GetShippersAsync(CancellationToken cancellationToken = default)
    {
        _permissions.RequireRead(_permissions.Shippers(_currentUser.Role));
        return (await _shippers.GetAllAsync(cancellationToken)).Select(x => x.ToDto()).ToList();
    }

    public async Task<IReadOnlyList<TerritoryReadDto>> GetTerritoriesAsync(CancellationToken cancellationToken = default)
    {
        var permission = _permissions.Territories(_currentUser.Role);
        _permissions.RequireRead(permission);
        var territories = await _territories.GetAllAsync(cancellationToken);
        if (permission is EntityPermission.Read or EntityPermission.Manage)
            return territories.Select(x => x.ToDto()).ToList();
        if (!_currentUser.EmployeeId.HasValue)
            throw new ForbiddenException("A simulated employee ID is required for territory-scoped access.");
        var employeeIds = new HashSet<int> { _currentUser.EmployeeId.Value };
        if (permission is EntityPermission.Team)
            foreach (var subordinate in await _employeeQueries.GetSubordinatesAsync(_currentUser.EmployeeId.Value, cancellationToken))
                employeeIds.Add(subordinate.Id);
        var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var employeeId in employeeIds)
            foreach (var assignment in await _employeeTerritories.GetByEmployeeIdAsync(employeeId, cancellationToken))
                ids.Add(assignment.TerritoryId);
        return territories.Where(x => ids.Contains(x.Id)).Select(x => x.ToDto()).ToList();
    }

    public async Task<IReadOnlyList<RegionReadDto>> GetRegionsAsync(CancellationToken cancellationToken = default)
    {
        _permissions.RequireRead(_permissions.Regions(_currentUser.Role));
        return (await _regions.GetAllAsync(cancellationToken)).Select(x => x.ToDto()).ToList();
    }

    public async Task<CategoryReadDto> CreateCategoryAsync(CreateCategoryDto dto, CancellationToken cancellationToken = default)
    {
        _permissions.RequireManage(_permissions.Categories(_currentUser.Role));
        var entity = new Category { CategoryName = dto.CategoryName, Description = dto.Description };
        entity.Id = await _categories.AddAsync(entity, cancellationToken);
        return entity.ToDto();
    }

    public async Task<CategoryReadDto> UpdateCategoryAsync(int id, UpdateCategoryDto dto, CancellationToken cancellationToken = default)
    {
        _permissions.RequireManage(_permissions.Categories(_currentUser.Role));
        var entity = await _categories.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Category '{id}' was not found.");
        entity.CategoryName = dto.CategoryName;
        entity.Description = dto.Description;
        if (!await _categories.UpdateAsync(entity, cancellationToken))
            throw new NotFoundException($"Category '{id}' was not found.");
        return entity.ToDto();
    }

    public async Task<bool> DeleteCategoryAsync(int id, CancellationToken cancellationToken = default)
    {
        _permissions.RequireManage(_permissions.Categories(_currentUser.Role));
        var deleted = await _categories.DeleteAsync(id, cancellationToken);
        if (!deleted)
            throw new NotFoundException($"Category '{id}' was not found.");
        return true;
    }
}
