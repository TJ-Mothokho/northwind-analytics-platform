namespace NorthWind.Application.DTOs.Supporting;

public sealed record CategoryReadDto(int Id, string CategoryName, string? Description);
public sealed record CreateCategoryDto(string CategoryName, string? Description);
public sealed record UpdateCategoryDto(string CategoryName, string? Description);

public sealed record SupplierReadDto(
    int Id, string CompanyName, string? ContactName, string? ContactTitle, string? Address,
    string? City, string? Region, string? PostalCode, string? Country, string? Phone, string? Fax, string? HomePage);
public sealed record CreateSupplierDto(
    string CompanyName, string? ContactName, string? ContactTitle, string? Address,
    string? City, string? Region, string? PostalCode, string? Country, string? Phone, string? Fax, string? HomePage);
public sealed record UpdateSupplierDto(
    string CompanyName, string? ContactName, string? ContactTitle, string? Address,
    string? City, string? Region, string? PostalCode, string? Country, string? Phone, string? Fax, string? HomePage);

public sealed record EmployeeReadDto(
    int Id, string LastName, string FirstName, string? Title, string? TitleOfCourtesy,
    DateTime? BirthDate, DateTime? HireDate, string? Address, string? City, string? Region,
    string? PostalCode, string? Country, string? HomePhone, string? Extension, int? ReportsTo);
public sealed record CreateEmployeeDto(
    string LastName, string FirstName, string? Title, string? TitleOfCourtesy,
    DateTime? BirthDate, DateTime? HireDate, string? Address, string? City, string? Region,
    string? PostalCode, string? Country, string? HomePhone, string? Extension, int? ReportsTo);
public sealed record UpdateEmployeeDto(
    string LastName, string FirstName, string? Title, string? TitleOfCourtesy,
    DateTime? BirthDate, DateTime? HireDate, string? Address, string? City, string? Region,
    string? PostalCode, string? Country, string? HomePhone, string? Extension, int? ReportsTo);

public sealed record ShipperReadDto(int Id, string CompanyName, string? Phone);
public sealed record CreateShipperDto(string CompanyName, string? Phone);
public sealed record UpdateShipperDto(string CompanyName, string? Phone);

public sealed record TerritoryReadDto(string Id, string TerritoryDescription, int RegionId);
public sealed record RegionReadDto(int Id, string RegionDescription);
public sealed record EmployeeTerritoryReadDto(int EmployeeId, string TerritoryId);
