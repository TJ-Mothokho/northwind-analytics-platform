# Stored procedures

One script per entity, named `<entity>.procedures.sql`. Every script uses `CREATE OR ALTER PROCEDURE`, so it can be re-run safely against `NorthWindDb` (Azure SQL or SQL Server 2016 SP1+).

| Script | Procedures for |
|---|---|
| `categories.procedures.sql` | `dbo.Categories` |
| `customers.procedures.sql` | `dbo.Customers` |
| `employees.procedures.sql` | `dbo.Employees` (plus the manager/team lookup) |
| `orders.procedures.sql` | `dbo.Orders` (plus customer, employee, date range, ship country and shipper lookups) |
| `order-details.procedures.sql` | `dbo.[Order Details]` (composite key) |
| `products.procedures.sql` | `dbo.Products` (plus category, supplier, active, discontinued and low-stock lookups) |
| `suppliers.procedures.sql` | `dbo.Suppliers` |
| `shippers.procedures.sql` | `dbo.Shippers` |
| `regions.procedures.sql` | `dbo.Region` |
| `territories.procedures.sql` | `dbo.Territories` |
| `employee-territories.procedures.sql` | `dbo.EmployeeTerritories` (composite key) |
| `customer-demographics.procedures.sql` | `dbo.CustomerDemographics` |
| `customer-customer-demo.procedures.sql` | `dbo.CustomerCustomerDemo` (composite key) |

## Naming pattern

`dbo.SP_<Action><TableName>`:

- `SP_Get{Table}ById`
- `SP_GetAll{Table}`
- `SP_Add{Table}`
- `SP_Update{Table}`
- `SP_Delete{Table}`

Extra lookups follow the same idea, for example `SP_GetOrdersByCustomerId` and `SP_GetProductsLowStock`. The names are built in `api/NorthWind.Infrastructure/Repository.cs` (generic) and in `api/NorthWind.Infrastructure/Repositories/` (entity-specific). `{Table}` is the plural entity name (`Category` becomes `Categories`), from `TableNameConvention`.

## What the API expects from each procedure

- **Result sets map by column name.** Dapper has no custom mapping, and entities use `Id`, so every `SELECT` aliases the key column (`CategoryID AS Id`).
- **Add, int key:** returns the new id as one scalar (`SELECT CAST(SCOPE_IDENTITY() AS INT)`).
- **Add, non-int key** (Customers, Territories, CustomerDemographics): the key is passed in as a parameter, and nothing needs to be returned.
- **Update and Delete:** return the affected row count as one scalar (`SELECT @@ROWCOUNT`). The API reads it to decide between success and not found.
- **Parameter names** match the entity property names, and the key parameter is `@{Entity}ID` (for example `@CategoryID`). Composite-key and custom procedures use the parameter names in the repository classes.
- **Key and filter parameters** that come from a route or query string are wider than the column (`NVARCHAR(50)`), so an over-long value matches nothing instead of being silently truncated. Parameters that carry stored data mirror the column type.
- `ntext` and `image` columns use `NVARCHAR(MAX)` and `VARBINARY(MAX)` parameters, because the old types are not allowed as parameter types.

## Assumptions

- The schema is the classic Northwind schema (`dbo.[Order Details]`, `dbo.Region`, `dbo.Territories`, and so on). If a table is named differently in `NorthWindDb`, change it in the script.
- The procedure scripts do not create tables.

## Running them

Run each script against `NorthWindDb` with the VS Code SQL extension, SSMS, Azure Data Studio, or `sqlcmd`:

```bash
for f in db/stored-procedures/*.procedures.sql; do
  sqlcmd -S <server> -d NorthWindDb -U <user> -P <password> -C -i "$f"
done
```
