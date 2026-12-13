# Stored procedures

One script per entity, named `<entity>.procedures.sql`. Every script uses `CREATE OR ALTER PROCEDURE`, so it can be re-run safely against `NorthWindDb` (Azure SQL or SQL Server 2016 SP1+).

## Run order

1. `db/migrations/001-add-soft-delete.sql` adds `IsDeleted` and `DeletedAt` to the 13 tables. The procedures reference these columns, so it must run first. It is safe to re-run and existing rows stay visible.
2. Every script in this folder, in any order.

The schema is the one created by Microsoft's `instnwnd (Azure SQL Database).sql` script (see the main README for the link).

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

## Soft delete

Nothing is ever removed from a table.

- **Delete** sets `IsDeleted = 1` and `DeletedAt` (UTC) and returns how many rows it flagged. Deleting something that is already deleted returns 0, which the API reports as not found.
- **Reads** (`Get...`) skip deleted rows, and **Update** does not touch them.
- **Orders:** `SP_DeleteOrders` also soft-deletes the order's lines in `[Order Details]`, in the same transaction. No other delete cascades.
- **Re-adding a key** that was soft-deleted (a customer id, territory id, demographic type, order line, employee territory or customer demographic link) brings the old row back with the new values instead of failing on the primary key. A live duplicate still fails.
- **Team lookup:** `SP_GetEmployeesByManagerId` walks through deleted employees, so a deleted manager's reports stay in the team, but deleted employees are not returned.
- `Products.Discontinued` is a separate business flag and is unrelated to soft delete.
- Related rows are not touched: a deleted customer's orders, or a deleted product's order lines, stay visible.

## What the API expects from each procedure

- **Result sets map by column name.** Dapper has no custom mapping, and entities use `Id`, so every `SELECT` aliases the key column (`CategoryID AS Id`).
- **Add, int key:** returns the new id as one scalar (`SELECT CAST(SCOPE_IDENTITY() AS INT)`).
- **Add, non-int key** (Customers, Territories, CustomerDemographics): the key is passed in as a parameter, and nothing needs to be returned.
- **Update and Delete:** return the affected row count as one scalar (`SELECT @@ROWCOUNT`). The API reads it to decide between success and not found.
- **Parameter names** match the entity property names, and the key parameter is `@{Entity}ID` (for example `@CategoryID`). Composite-key and custom procedures use the parameter names in the repository classes.
- **Key and filter parameters** that come from a route or query string are wider than the column (`NVARCHAR(50)`), so an over-long value matches nothing instead of being silently truncated. Parameters that carry stored data mirror the column type.
- `ntext` and `image` columns use `NVARCHAR(MAX)` and `VARBINARY(MAX)` parameters, because the old types are not allowed as parameter types.

## Running them

Run each script against `NorthWindDb` with the VS Code SQL extension, SSMS, Azure Data Studio, or `sqlcmd`:

```bash
sqlcmd -S <server> -d NorthWindDb -U <user> -P <password> -C -i db/migrations/001-add-soft-delete.sql
for f in db/stored-procedures/*.procedures.sql; do
  sqlcmd -S <server> -d NorthWindDb -U <user> -P <password> -C -i "$f"
done
```
