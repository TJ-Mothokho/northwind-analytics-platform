using FluentValidation;
using NorthWind.Application.DTOs.Customers;
using NorthWind.Application.DTOs.OrderDetails;
using NorthWind.Application.DTOs.Orders;
using NorthWind.Application.DTOs.Products;
using NorthWind.Application.DTOs.Supporting;

namespace NorthWind.Application.Validators;

public sealed class CreateCustomerValidator : AbstractValidator<CreateCustomerDto>
{
    public CreateCustomerValidator()
    {
        RuleFor(x => x.Id).NotEmpty().Length(5);
        RuleFor(x => x.CompanyName).NotEmpty().MaximumLength(40);
        RuleFor(x => x.ContactName).MaximumLength(30);
        RuleFor(x => x.ContactTitle).MaximumLength(30);
        RuleFor(x => x.Address).MaximumLength(60);
        RuleFor(x => x.City).MaximumLength(15);
        RuleFor(x => x.Region).MaximumLength(15);
        RuleFor(x => x.PostalCode).MaximumLength(10);
        RuleFor(x => x.Country).MaximumLength(15);
        RuleFor(x => x.Phone).MaximumLength(24);
        RuleFor(x => x.Fax).MaximumLength(24);
    }
}

public sealed class UpdateCustomerValidator : AbstractValidator<UpdateCustomerDto>
{
    public UpdateCustomerValidator()
    {
        RuleFor(x => x.CompanyName).NotEmpty().MaximumLength(40);
        RuleFor(x => x.ContactName).MaximumLength(30);
        RuleFor(x => x.ContactTitle).MaximumLength(30);
        RuleFor(x => x.Address).MaximumLength(60);
        RuleFor(x => x.City).MaximumLength(15);
        RuleFor(x => x.Region).MaximumLength(15);
        RuleFor(x => x.PostalCode).MaximumLength(10);
        RuleFor(x => x.Country).MaximumLength(15);
        RuleFor(x => x.Phone).MaximumLength(24);
        RuleFor(x => x.Fax).MaximumLength(24);
    }
}

public sealed class CreateOrderValidator : AbstractValidator<CreateOrderDto>
{
    public CreateOrderValidator()
    {
        RuleFor(x => x.CustomerId).Must(x => x is null || x.Length == 5);
        RuleFor(x => x.EmployeeId).GreaterThan(0).When(x => x.EmployeeId.HasValue);
        RuleFor(x => x.ShipVia).GreaterThan(0).When(x => x.ShipVia.HasValue);
        RuleFor(x => x.Freight).GreaterThanOrEqualTo(0).When(x => x.Freight.HasValue);
        RuleFor(x => x.ShipName).MaximumLength(40);
        RuleFor(x => x.ShipAddress).MaximumLength(60);
        RuleFor(x => x.ShipCity).MaximumLength(15);
        RuleFor(x => x.ShipRegion).MaximumLength(15);
        RuleFor(x => x.ShipPostalCode).MaximumLength(10);
        RuleFor(x => x.ShipCountry).MaximumLength(15);
    }
}

public sealed class UpdateOrderValidator : AbstractValidator<UpdateOrderDto>
{
    public UpdateOrderValidator()
    {
        RuleFor(x => x.CustomerId).Must(x => x is null || x.Length == 5);
        RuleFor(x => x.EmployeeId).GreaterThan(0).When(x => x.EmployeeId.HasValue);
        RuleFor(x => x.ShipVia).GreaterThan(0).When(x => x.ShipVia.HasValue);
        RuleFor(x => x.Freight).GreaterThanOrEqualTo(0).When(x => x.Freight.HasValue);
    }
}

public sealed class UpsertOrderDetailValidator : AbstractValidator<UpsertOrderDetailDto>
{
    public UpsertOrderDetailValidator()
    {
        RuleFor(x => x.OrderId).GreaterThan(0);
        RuleFor(x => x.ProductId).GreaterThan(0);
        RuleFor(x => x.UnitPrice).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Quantity).GreaterThan((short)0);
        RuleFor(x => x.Discount).InclusiveBetween(0f, 1f);
    }
}

public sealed class CreateProductValidator : AbstractValidator<CreateProductDto>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.ProductName).NotEmpty().MaximumLength(40);
        RuleFor(x => x.SupplierId).GreaterThan(0).When(x => x.SupplierId.HasValue);
        RuleFor(x => x.CategoryId).GreaterThan(0).When(x => x.CategoryId.HasValue);
        RuleFor(x => x.QuantityPerUnit).MaximumLength(20);
        RuleFor(x => x.UnitPrice).GreaterThanOrEqualTo(0).When(x => x.UnitPrice.HasValue);
        RuleFor(x => x.UnitsInStock).GreaterThanOrEqualTo((short)0).When(x => x.UnitsInStock.HasValue);
        RuleFor(x => x.UnitsOnOrder).GreaterThanOrEqualTo((short)0).When(x => x.UnitsOnOrder.HasValue);
        RuleFor(x => x.ReorderLevel).GreaterThanOrEqualTo((short)0).When(x => x.ReorderLevel.HasValue);
    }
}

public sealed class UpdateProductValidator : AbstractValidator<UpdateProductDto>
{
    public UpdateProductValidator()
    {
        RuleFor(x => x.ProductName).NotEmpty().MaximumLength(40);
        RuleFor(x => x.SupplierId).GreaterThan(0).When(x => x.SupplierId.HasValue);
        RuleFor(x => x.CategoryId).GreaterThan(0).When(x => x.CategoryId.HasValue);
        RuleFor(x => x.QuantityPerUnit).MaximumLength(20);
        RuleFor(x => x.UnitPrice).GreaterThanOrEqualTo(0).When(x => x.UnitPrice.HasValue);
        RuleFor(x => x.UnitsInStock).GreaterThanOrEqualTo((short)0).When(x => x.UnitsInStock.HasValue);
        RuleFor(x => x.UnitsOnOrder).GreaterThanOrEqualTo((short)0).When(x => x.UnitsOnOrder.HasValue);
        RuleFor(x => x.ReorderLevel).GreaterThanOrEqualTo((short)0).When(x => x.ReorderLevel.HasValue);
    }
}
