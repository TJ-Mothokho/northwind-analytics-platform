using FluentValidation;
using Microsoft.Extensions.Logging;
using NorthWind.Application.Authorization;
using NorthWind.Application.DTOs.Products;
using NorthWind.Application.Exceptions;
using NorthWind.Application.Interfaces;
using NorthWind.Application.Interfaces.Services;
using NorthWind.Application.Mappings;
using NorthWind.Domain.Entities;

namespace NorthWind.Application.Services;

public sealed class ProductService : IProductService
{
    private readonly IRepository<Product, int> _products;
    private readonly IProductRepository _productQueries;
    private readonly ICurrentUserContext _currentUser;
    private readonly PermissionPolicy _permissions;
    private readonly IValidator<CreateProductDto> _createValidator;
    private readonly IValidator<UpdateProductDto> _updateValidator;
    private readonly ILogger<ProductService> _logger;

    public ProductService(
        IRepository<Product, int> products,
        IProductRepository productQueries,
        ICurrentUserContext currentUser,
        PermissionPolicy permissions,
        IValidator<CreateProductDto> createValidator,
        IValidator<UpdateProductDto> updateValidator,
        ILogger<ProductService> logger)
    {
        _products = products;
        _productQueries = productQueries;
        _currentUser = currentUser;
        _permissions = permissions;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _logger = logger;
    }

    public async Task<IReadOnlyList<ProductReadDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        _permissions.RequireRead(_permissions.Products(_currentUser.Role));
        var products = await _products.GetAllAsync(cancellationToken);
        return products.Select(x => x.ToDto()).ToList();
    }

    public async Task<IReadOnlyList<ProductReadDto>> GetLowStockAsync(CancellationToken cancellationToken = default)
    {
        var permission = _permissions.Products(_currentUser.Role);
        if (permission is not EntityPermission.Manage && permission is not EntityPermission.Read)
            throw new ForbiddenException("The current role cannot view inventory.");
        var products = await _productQueries.GetLowStockAsync(cancellationToken);
        _logger.LogInformation("Low-stock products were retrieved; product count {ProductCount}", products.Count);
        return products.Select(x => x.ToDto()).ToList();
    }

    public async Task<IReadOnlyList<ProductReadDto>> GetByCategoryAsync(int categoryId, CancellationToken cancellationToken = default)
    {
        _permissions.RequireRead(_permissions.Products(_currentUser.Role));
        var products = await _productQueries.GetByCategoryIdAsync(categoryId, cancellationToken);
        return products.Select(x => x.ToDto()).ToList();
    }

    public async Task<IReadOnlyList<ProductReadDto>> GetBySupplierAsync(int supplierId, CancellationToken cancellationToken = default)
    {
        var permission = _permissions.Products(_currentUser.Role);
        _permissions.RequireRead(permission);
        var products = await _productQueries.GetBySupplierIdAsync(supplierId, cancellationToken);
        return products.Select(x => x.ToDto()).ToList();
    }

    public async Task<ProductReadDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        _permissions.RequireRead(_permissions.Products(_currentUser.Role));
        var product = await _products.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Product '{id}' was not found.");
        return product.ToDto();
    }

    public async Task<ProductReadDto> CreateAsync(CreateProductDto dto, CancellationToken cancellationToken = default)
    {
        _permissions.RequireManage(_permissions.Products(_currentUser.Role));
        await ValidateAsync(_createValidator, dto, cancellationToken);
        var entity = dto.ToEntity();
        entity.Id = await _products.AddAsync(entity, cancellationToken);
        _logger.LogInformation("Product {ProductId} was created", entity.Id);
        return entity.ToDto();
    }

    public async Task<ProductReadDto> UpdateAsync(int id, UpdateProductDto dto, CancellationToken cancellationToken = default)
    {
        _permissions.RequireManage(_permissions.Products(_currentUser.Role));
        await ValidateAsync(_updateValidator, dto, cancellationToken);
        var entity = await _products.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Product '{id}' was not found.");
        dto.ApplyTo(entity);
        if (!await _products.UpdateAsync(entity, cancellationToken))
            throw new NotFoundException($"Product '{id}' was not found.");
        _logger.LogInformation("Product {ProductId} was updated", id);
        return entity.ToDto();
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        _permissions.RequireManage(_permissions.Products(_currentUser.Role));
        var deleted = await _products.DeleteAsync(id, cancellationToken);
        if (!deleted)
            throw new NotFoundException($"Product '{id}' was not found.");
        _logger.LogInformation("Product {ProductId} was deleted", id);
        return true;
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
