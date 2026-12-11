using NorthWind.Application.DTOs.Customers;
using NorthWind.Application.DTOs.OrderDetails;
using NorthWind.Application.DTOs.Orders;
using NorthWind.Application.DTOs.Products;
using NorthWind.Application.DTOs.Supporting;
using NorthWind.Domain.Entities;

namespace NorthWind.Application.Mappings;

public static class EntityMappings
{
    public static CustomerReadDto ToDto(this Customer entity) => new(
        entity.Id, entity.CompanyName, entity.ContactName, entity.ContactTitle, entity.Address,
        entity.City, entity.Region, entity.PostalCode, entity.Country, entity.Phone, entity.Fax);

    public static Customer ToEntity(this CreateCustomerDto dto) => new()
    {
        Id = dto.Id,
        CompanyName = dto.CompanyName,
        ContactName = dto.ContactName,
        ContactTitle = dto.ContactTitle,
        Address = dto.Address,
        City = dto.City,
        Region = dto.Region,
        PostalCode = dto.PostalCode,
        Country = dto.Country,
        Phone = dto.Phone,
        Fax = dto.Fax
    };

    public static void ApplyTo(this UpdateCustomerDto dto, Customer entity)
    {
        entity.CompanyName = dto.CompanyName;
        entity.ContactName = dto.ContactName;
        entity.ContactTitle = dto.ContactTitle;
        entity.Address = dto.Address;
        entity.City = dto.City;
        entity.Region = dto.Region;
        entity.PostalCode = dto.PostalCode;
        entity.Country = dto.Country;
        entity.Phone = dto.Phone;
        entity.Fax = dto.Fax;
    }

    public static OrderReadDto ToDto(this Order entity) => new(
        entity.Id, entity.CustomerId, entity.EmployeeId, entity.OrderDate, entity.RequiredDate,
        entity.ShippedDate, entity.ShipVia, entity.Freight, entity.ShipName, entity.ShipAddress,
        entity.ShipCity, entity.ShipRegion, entity.ShipPostalCode, entity.ShipCountry);

    public static Order ToEntity(this CreateOrderDto dto) => new()
    {
        CustomerId = dto.CustomerId,
        EmployeeId = dto.EmployeeId,
        OrderDate = dto.OrderDate,
        RequiredDate = dto.RequiredDate,
        ShippedDate = dto.ShippedDate,
        ShipVia = dto.ShipVia,
        Freight = dto.Freight,
        ShipName = dto.ShipName,
        ShipAddress = dto.ShipAddress,
        ShipCity = dto.ShipCity,
        ShipRegion = dto.ShipRegion,
        ShipPostalCode = dto.ShipPostalCode,
        ShipCountry = dto.ShipCountry
    };

    public static void ApplyTo(this UpdateOrderDto dto, Order entity)
    {
        entity.CustomerId = dto.CustomerId;
        entity.EmployeeId = dto.EmployeeId;
        entity.OrderDate = dto.OrderDate;
        entity.RequiredDate = dto.RequiredDate;
        entity.ShippedDate = dto.ShippedDate;
        entity.ShipVia = dto.ShipVia;
        entity.Freight = dto.Freight;
        entity.ShipName = dto.ShipName;
        entity.ShipAddress = dto.ShipAddress;
        entity.ShipCity = dto.ShipCity;
        entity.ShipRegion = dto.ShipRegion;
        entity.ShipPostalCode = dto.ShipPostalCode;
        entity.ShipCountry = dto.ShipCountry;
    }

    public static OrderDetailReadDto ToDto(this OrderDetail entity) => new(
        entity.OrderId, entity.ProductId, entity.UnitPrice, entity.Quantity, entity.Discount);

    public static OrderDetail ToEntity(this UpsertOrderDetailDto dto) => new()
    {
        OrderId = dto.OrderId,
        ProductId = dto.ProductId,
        UnitPrice = dto.UnitPrice,
        Quantity = dto.Quantity,
        Discount = dto.Discount
    };

    public static ProductReadDto ToDto(this Product entity) => new(
        entity.Id, entity.ProductName, entity.SupplierId, entity.CategoryId, entity.QuantityPerUnit,
        entity.UnitPrice, entity.UnitsInStock, entity.UnitsOnOrder, entity.ReorderLevel, entity.Discontinued);

    public static Product ToEntity(this CreateProductDto dto) => new()
    {
        ProductName = dto.ProductName,
        SupplierId = dto.SupplierId,
        CategoryId = dto.CategoryId,
        QuantityPerUnit = dto.QuantityPerUnit,
        UnitPrice = dto.UnitPrice,
        UnitsInStock = dto.UnitsInStock,
        UnitsOnOrder = dto.UnitsOnOrder,
        ReorderLevel = dto.ReorderLevel,
        Discontinued = dto.Discontinued
    };

    public static void ApplyTo(this UpdateProductDto dto, Product entity)
    {
        entity.ProductName = dto.ProductName;
        entity.SupplierId = dto.SupplierId;
        entity.CategoryId = dto.CategoryId;
        entity.QuantityPerUnit = dto.QuantityPerUnit;
        entity.UnitPrice = dto.UnitPrice;
        entity.UnitsInStock = dto.UnitsInStock;
        entity.UnitsOnOrder = dto.UnitsOnOrder;
        entity.ReorderLevel = dto.ReorderLevel;
        entity.Discontinued = dto.Discontinued;
    }

    public static CategoryReadDto ToDto(this Category entity) => new(entity.Id, entity.CategoryName, entity.Description);
    public static SupplierReadDto ToDto(this Supplier entity) => new(
        entity.Id, entity.CompanyName, entity.ContactName, entity.ContactTitle, entity.Address,
        entity.City, entity.Region, entity.PostalCode, entity.Country, entity.Phone, entity.Fax, entity.HomePage);
    public static EmployeeReadDto ToDto(this Employee entity) => new(
        entity.Id, entity.LastName, entity.FirstName, entity.Title, entity.TitleOfCourtesy,
        entity.BirthDate, entity.HireDate, entity.Address, entity.City, entity.Region,
        entity.PostalCode, entity.Country, entity.HomePhone, entity.Extension, entity.ReportsTo);
    public static ShipperReadDto ToDto(this Shipper entity) => new(entity.Id, entity.CompanyName, entity.Phone);
    public static TerritoryReadDto ToDto(this Territory entity) => new(entity.Id, entity.TerritoryDescription, entity.RegionId);
    public static RegionReadDto ToDto(this Region entity) => new(entity.Id, entity.RegionDescription);
}
