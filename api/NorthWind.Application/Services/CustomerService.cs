using FluentValidation;
using Microsoft.Extensions.Logging;
using NorthWind.Application.Authorization;
using NorthWind.Application.DTOs.Customers;
using NorthWind.Application.Exceptions;
using NorthWind.Application.Interfaces;
using NorthWind.Application.Interfaces.Services;
using NorthWind.Application.Mappings;
using NorthWind.Domain.Entities;

namespace NorthWind.Application.Services;

public sealed class CustomerService : ICustomerService
{
    private readonly IRepository<Customer, string> _customers;
    private readonly IOrderRepository _orders;
    private readonly IEmployeeRepository _employees;
    private readonly ICurrentUserContext _currentUser;
    private readonly PermissionPolicy _permissions;
    private readonly IValidator<CreateCustomerDto> _createValidator;
    private readonly IValidator<UpdateCustomerDto> _updateValidator;
    private readonly ILogger<CustomerService> _logger;

    public CustomerService(
        IRepository<Customer, string> customers,
        IOrderRepository orders,
        IEmployeeRepository employees,
        ICurrentUserContext currentUser,
        PermissionPolicy permissions,
        IValidator<CreateCustomerDto> createValidator,
        IValidator<UpdateCustomerDto> updateValidator,
        ILogger<CustomerService> logger)
    {
        _customers = customers;
        _orders = orders;
        _employees = employees;
        _currentUser = currentUser;
        _permissions = permissions;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _logger = logger;
    }

    public async Task<IReadOnlyList<CustomerReadDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var permission = _permissions.Customers(_currentUser.Role);
        _permissions.RequireRead(permission);

        var all = await _customers.GetAllAsync(cancellationToken);
        var allowedIds = await GetAllowedCustomerIdsAsync(permission, cancellationToken);
        if (allowedIds is null)
            return all.Select(x => x.ToDto()).ToList();

        return all.Where(x => allowedIds.Contains(x.Id)).Select(x => x.ToDto()).ToList();
    }

    public async Task<CustomerReadDto> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var permission = _permissions.Customers(_currentUser.Role);
        _permissions.RequireRead(permission);
        var customer = await _customers.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Customer '{id}' was not found.");
        var allowedIds = await GetAllowedCustomerIdsAsync(permission, cancellationToken);
        if (allowedIds is not null && !allowedIds.Contains(id))
            throw new ForbiddenException("The current role cannot access this customer.");
        return customer.ToDto();
    }

    public async Task<CustomerReadDto> CreateAsync(CreateCustomerDto dto, CancellationToken cancellationToken = default)
    {
        _permissions.RequireManage(_permissions.Customers(_currentUser.Role));
        await ValidateAsync(_createValidator, dto, cancellationToken);
        var entity = dto.ToEntity();
        await _customers.AddAsync(entity, cancellationToken);
        _logger.LogInformation("Customer {CustomerId} was created", entity.Id);
        return entity.ToDto();
    }

    public async Task<CustomerReadDto> UpdateAsync(string id, UpdateCustomerDto dto, CancellationToken cancellationToken = default)
    {
        _permissions.RequireManage(_permissions.Customers(_currentUser.Role));
        await ValidateAsync(_updateValidator, dto, cancellationToken);
        var entity = await _customers.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Customer '{id}' was not found.");
        dto.ApplyTo(entity);
        if (!await _customers.UpdateAsync(entity, cancellationToken))
            throw new NotFoundException($"Customer '{id}' was not found.");
        _logger.LogInformation("Customer {CustomerId} was updated", id);
        return entity.ToDto();
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        _permissions.RequireManage(_permissions.Customers(_currentUser.Role));
        var deleted = await _customers.DeleteAsync(id, cancellationToken);
        if (!deleted)
            throw new NotFoundException($"Customer '{id}' was not found.");
        _logger.LogInformation("Customer {CustomerId} was deleted", id);
        return true;
    }

    private async Task<HashSet<string>?> GetAllowedCustomerIdsAsync(
        EntityPermission permission,
        CancellationToken cancellationToken)
    {
        if (permission is EntityPermission.Read or EntityPermission.Manage or EntityPermission.All)
            return null;

        var employeeIds = await GetScopedEmployeeIdsAsync(permission, cancellationToken);
        var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var employeeId in employeeIds)
        {
            foreach (var order in await _orders.GetByEmployeeIdAsync(employeeId, cancellationToken))
            {
                if (!string.IsNullOrEmpty(order.CustomerId))
                    ids.Add(order.CustomerId);
            }
        }
        return ids;
    }

    private async Task<IReadOnlyList<int>> GetScopedEmployeeIdsAsync(
        EntityPermission permission,
        CancellationToken cancellationToken)
    {
        if (permission is EntityPermission.Own)
        {
            if (!_currentUser.EmployeeId.HasValue)
                throw new ForbiddenException("A simulated employee ID is required for employee-scoped access.");
            return [_currentUser.EmployeeId.Value];
        }

        if (!_currentUser.EmployeeId.HasValue)
            throw new ForbiddenException("A simulated employee ID is required for team-scoped access.");

        var managerId = _currentUser.EmployeeId.Value;
        var subordinates = await _employees.GetSubordinatesAsync(managerId, cancellationToken);
        return subordinates.Select(x => x.Id).Append(managerId).Distinct().ToList();
    }

    private static async Task ValidateAsync<T>(IValidator<T> validator, T dto, CancellationToken cancellationToken)
    {
        var result = await validator.ValidateAsync(dto, cancellationToken);
        if (!result.IsValid)
        {
            var errors = result.Errors
                .GroupBy(x => x.PropertyName)
                .ToDictionary(x => x.Key, x => x.Select(e => e.ErrorMessage).Distinct().ToArray());
            throw new Application.Exceptions.ValidationException(errors);
        }
    }
}
