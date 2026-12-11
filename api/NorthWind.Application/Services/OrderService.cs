using FluentValidation;
using Microsoft.Extensions.Logging;
using NorthWind.Application.Authorization;
using NorthWind.Application.DTOs;
using NorthWind.Application.DTOs.OrderDetails;
using NorthWind.Application.DTOs.Orders;
using NorthWind.Application.Exceptions;
using NorthWind.Application.Interfaces;
using NorthWind.Application.Interfaces.Services;
using NorthWind.Application.Mappings;
using NorthWind.Domain.Entities;

namespace NorthWind.Application.Services;

public sealed class OrderService : IOrderService
{
    private readonly IRepository<Order, int> _orders;
    private readonly IOrderRepository _orderQueries;
    private readonly IOrderDetailRepository _orderDetails;
    private readonly IEmployeeRepository _employees;
    private readonly ICurrentUserContext _currentUser;
    private readonly PermissionPolicy _permissions;
    private readonly IValidator<CreateOrderDto> _createValidator;
    private readonly IValidator<UpdateOrderDto> _updateValidator;
    private readonly IValidator<UpsertOrderDetailDto> _detailValidator;
    private readonly ILogger<OrderService> _logger;

    public OrderService(
        IRepository<Order, int> orders,
        IOrderRepository orderQueries,
        IOrderDetailRepository orderDetails,
        IEmployeeRepository employees,
        ICurrentUserContext currentUser,
        PermissionPolicy permissions,
        IValidator<CreateOrderDto> createValidator,
        IValidator<UpdateOrderDto> updateValidator,
        IValidator<UpsertOrderDetailDto> detailValidator,
        ILogger<OrderService> logger)
    {
        _orders = orders;
        _orderQueries = orderQueries;
        _orderDetails = orderDetails;
        _employees = employees;
        _currentUser = currentUser;
        _permissions = permissions;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _detailValidator = detailValidator;
        _logger = logger;
    }

    public async Task<IReadOnlyList<OrderReadDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var permission = _permissions.Orders(_currentUser.Role);
        _permissions.RequireRead(permission);
        var employeeIds = await GetScopedEmployeeIdsAsync(permission, cancellationToken);
        if (employeeIds is null)
            return (await _orders.GetAllAsync(cancellationToken)).Select(x => x.ToDto()).ToList();

        var result = new List<Order>();
        foreach (var employeeId in employeeIds)
            result.AddRange(await _orderQueries.GetByEmployeeIdAsync(employeeId, cancellationToken));
        return result.GroupBy(x => x.Id).Select(x => x.First().ToDto()).ToList();
    }

    public async Task<IReadOnlyList<OrderReadDto>> GetByDateRangeAsync(DateRangeDto dto, CancellationToken cancellationToken = default)
    {
        if (dto.StartDateInclusive >= dto.EndDateExclusive)
            throw new Application.Exceptions.InvalidOperationException("The date range end must be later than the start.");
        var permission = _permissions.Orders(_currentUser.Role);
        _permissions.RequireRead(permission);
        var scoped = await GetScopedEmployeeIdsAsync(permission, cancellationToken);
        var result = await _orderQueries.GetByDateRangeAsync(dto.StartDateInclusive, dto.EndDateExclusive, cancellationToken);
        if (scoped is not null)
            result = result.Where(x => x.EmployeeId.HasValue && scoped.Contains(x.EmployeeId.Value)).ToList();
        return result.Select(x => x.ToDto()).ToList();
    }

    public async Task<OrderReadDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var permission = _permissions.Orders(_currentUser.Role);
        _permissions.RequireRead(permission);
        var order = await _orders.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Order '{id}' was not found.");
        await EnsureOrderInScopeAsync(order, permission, cancellationToken);
        return order.ToDto();
    }

    public async Task<OrderReadDto> CreateAsync(CreateOrderDto dto, CancellationToken cancellationToken = default)
    {
        _permissions.RequireManage(_permissions.Orders(_currentUser.Role));
        await ValidateAsync(_createValidator, dto, cancellationToken);
        var entity = dto.ToEntity();
        var id = await _orders.AddAsync(entity, cancellationToken);
        entity.Id = id;
        _logger.LogInformation("Order {OrderId} was created", id);
        return entity.ToDto();
    }

    public async Task<OrderReadDto> UpdateAsync(int id, UpdateOrderDto dto, CancellationToken cancellationToken = default)
    {
        _permissions.RequireManage(_permissions.Orders(_currentUser.Role));
        await ValidateAsync(_updateValidator, dto, cancellationToken);
        var entity = await _orders.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Order '{id}' was not found.");
        dto.ApplyTo(entity);
        if (!await _orders.UpdateAsync(entity, cancellationToken))
            throw new NotFoundException($"Order '{id}' was not found.");
        _logger.LogInformation("Order {OrderId} was updated", id);
        return entity.ToDto();
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        _permissions.RequireManage(_permissions.Orders(_currentUser.Role));
        var deleted = await _orders.DeleteAsync(id, cancellationToken);
        if (!deleted)
            throw new NotFoundException($"Order '{id}' was not found.");
        _logger.LogInformation("Order {OrderId} was deleted", id);
        return true;
    }

    public async Task<IReadOnlyList<OrderDetailReadDto>> GetDetailsAsync(int orderId, CancellationToken cancellationToken = default)
    {
        var permission = _permissions.OrderDetails(_currentUser.Role);
        _permissions.RequireRead(permission);
        var order = await _orders.GetByIdAsync(orderId, cancellationToken)
            ?? throw new NotFoundException($"Order '{orderId}' was not found.");
        await EnsureOrderInScopeAsync(order, permission, cancellationToken);
        var details = await _orderDetails.GetByOrderIdAsync(orderId, cancellationToken);
        return details.Select(x => x.ToDto()).ToList();
    }

    public async Task<OrderDetailReadDto> AddDetailAsync(UpsertOrderDetailDto dto, CancellationToken cancellationToken = default)
    {
        _permissions.RequireManage(_permissions.OrderDetails(_currentUser.Role));
        var result = await _detailValidator.ValidateAsync(dto, cancellationToken);
        if (!result.IsValid)
        {
            var errors = result.Errors.GroupBy(x => x.PropertyName)
                .ToDictionary(x => x.Key, x => x.Select(e => e.ErrorMessage).Distinct().ToArray());
            throw new Application.Exceptions.ValidationException(errors);
        }

        var order = await _orders.GetByIdAsync(dto.OrderId, cancellationToken)
            ?? throw new NotFoundException($"Order '{dto.OrderId}' was not found.");
        await _orderDetails.AddAsync(dto.ToEntity(), cancellationToken);
        var detail = await _orderDetails.GetByKeyAsync(dto.OrderId, dto.ProductId, cancellationToken)
            ?? throw new NotFoundException("The order detail could not be retrieved after creation.");
        _logger.LogInformation(
            "Order detail for order {OrderId} and product {ProductId} was created",
            dto.OrderId,
            dto.ProductId);
        return detail.ToDto();
    }

    public async Task<OrderDetailReadDto> UpdateDetailAsync(UpsertOrderDetailDto dto, CancellationToken cancellationToken = default)
    {
        _permissions.RequireManage(_permissions.OrderDetails(_currentUser.Role));
        var result = await _detailValidator.ValidateAsync(dto, cancellationToken);
        if (!result.IsValid)
        {
            var errors = result.Errors.GroupBy(x => x.PropertyName)
                .ToDictionary(x => x.Key, x => x.Select(e => e.ErrorMessage).Distinct().ToArray());
            throw new Application.Exceptions.ValidationException(errors);
        }

        var entity = dto.ToEntity();
        if (!await _orderDetails.UpdateAsync(entity, cancellationToken))
            throw new NotFoundException($"Order detail '{dto.OrderId}/{dto.ProductId}' was not found.");
        _logger.LogInformation(
            "Order detail for order {OrderId} and product {ProductId} was updated",
            dto.OrderId,
            dto.ProductId);
        return entity.ToDto();
    }

    public async Task<bool> DeleteDetailAsync(int orderId, int productId, CancellationToken cancellationToken = default)
    {
        _permissions.RequireManage(_permissions.OrderDetails(_currentUser.Role));
        var deleted = await _orderDetails.DeleteAsync(orderId, productId, cancellationToken);
        if (!deleted)
            throw new NotFoundException($"Order detail '{orderId}/{productId}' was not found.");
        _logger.LogInformation(
            "Order detail for order {OrderId} and product {ProductId} was deleted",
            orderId,
            productId);
        return true;
    }

    private async Task<HashSet<int>?> GetScopedEmployeeIdsAsync(EntityPermission permission, CancellationToken cancellationToken)
    {
        if (permission is EntityPermission.Read or EntityPermission.Manage)
            return null;
        if (!_currentUser.EmployeeId.HasValue)
            throw new ForbiddenException("A simulated employee ID is required for employee-scoped access.");
        var employeeId = _currentUser.EmployeeId.Value;
        if (permission is EntityPermission.Own)
            return [employeeId];
        var subordinates = await _employees.GetSubordinatesAsync(employeeId, cancellationToken);
        return subordinates.Select(x => x.Id).Append(employeeId).ToHashSet();
    }

    private async Task EnsureOrderInScopeAsync(Order order, EntityPermission permission, CancellationToken cancellationToken)
    {
        var scoped = await GetScopedEmployeeIdsAsync(permission, cancellationToken);
        if (scoped is not null &&
            (!order.EmployeeId.HasValue || !scoped.Contains(order.EmployeeId.Value)))
            throw new ForbiddenException("The current role cannot access this order.");
    }

    private static async Task ValidateAsync<T>(IValidator<T> validator, T dto, CancellationToken cancellationToken)
    {
        var result = await validator.ValidateAsync(dto, cancellationToken);
        if (!result.IsValid)
        {
            var errors = result.Errors.GroupBy(x => x.PropertyName)
                .ToDictionary(x => x.Key, x => x.Select(e => e.ErrorMessage).Distinct().ToArray());
            throw new Application.Exceptions.ValidationException(errors);
        }
    }
}
