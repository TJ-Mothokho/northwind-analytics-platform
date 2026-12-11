# Web API

## Current architecture audit

- The API targets .NET 10 and is divided into `NorthWind.API`, `NorthWind.Application`, `NorthWind.Domain`, and `NorthWind.Infrastructure`.
- `IRepository<TEntity, TId>` and `Repository<TEntity, TId>` provide asynchronous generic CRUD through Dapper stored-procedure calls. Infrastructure creates SQL Server connections through `IDbConnectionFactory`; the repository passes cancellation tokens to Dapper.
- The generic procedure convention is documented in `NorthWind.Infrastructure/Repository.cs`: `dbo.SP_Get{Table}ById`, `dbo.SP_GetAll{Table}`, `dbo.SP_Add{Table}`, `dbo.SP_Update{Table}`, and `dbo.SP_Delete{Table}`. The corresponding key parameter is `@{KeyName}`.
- `db/README.md` documents the Northwind tables and relationships, but this repository has no SQL procedure scripts or established SQL-script directory/convention. Specialized repository interfaces and Dapper implementations now exist for the filtered operations below; no reporting-query layer exists.
- The entity classes use `Id` for single-column keys, while database primary-key columns use names such as `CustomerID` and `OrderID`. Stored procedures must return those keys under the entity property name (for example `CustomerID AS Id`) for Dapper's default mapping. The generic repository cannot represent composite keys.
- No authentication system is configured. `Program.cs` currently calls `UseAuthorization`, but there is no role-context implementation or role policy in this project.

The schema and relationship findings here are based on the checked-in ERD, not live database metadata or DDL. Validate them against the deployed database before adding SQL.

## Simulated role request context

This is a development-only role simulation, not identity or production authorization.

| Header | Contract |
|---|---|
| `X-Northwind-Role` | Required; one of `SalesRep`, `SalesManager`, `Leadership`, `InventoryPurchasingCoordinator`, `FulfillmentLogisticsCoordinator`, `DataAnalyst`, or `Admin`. Do not accept arbitrary role strings. |
| `X-Northwind-Employee-Id` | Optional positive Northwind `EmployeeID`; required by the future application layer for employee- or team-scoped operations. Validate that the employee exists before using it. |

The future request-context component should parse the headers into a role value and optional employee ID, without itself granting entity permissions. Missing or malformed role/context values should produce a client error (400); a recognized role that is not permitted to perform an operation should produce 403 in the future application layer. Neither header is trustworthy authentication: a caller can select any role or employee ID. Do not expose this simulation as a production security boundary.

Scope rules required in the future application layer:

- Sales Rep orders must be filtered by `Orders.EmployeeID` from the simulated context. The role alone must never expose all employees' orders.
- Northwind has no direct customer-owner/assignment column or table. A provisional "own customer" view can only be derived from customers with orders assigned to the employee; customer history must likewise be limited to that employee's orders. If customers need one authoritative owner, the schema needs a real assignment source.
- Employees have a nullable self-reference `ReportsTo`, and employees are assigned territories through `EmployeeTerritories`. `GetSubordinatesAsync` is specified to return all direct and indirect reports, excluding the manager. The schema has no separate sales-team entity.
- Territory assignment can be derived from `EmployeeTerritories`; it does not associate an employee with a customer or a geographic sales region independently of those assignments.

## Initial entity permissions

`Own`, `Team`, and `Assigned` are row scopes, not CRUD verbs. `Read` is retrieval only. `Manage` means the application may permit appropriate retrieval/create/update/delete operations; entity-specific validation and safe deletion rules still belong in the application layer. The manager scope is team-only, not unrestricted organization-wide access.

| Entity | Sales Rep | Sales Manager | Leadership | Inventory & Purchasing | Fulfillment & Logistics | Data Analyst | Admin |
|---|---|---|---|---|---|---|---|
| Customers | Own | Team | Read | None | Read | Read | Manage |
| Orders | Own | Team | Read | Read | Manage | Read | Manage |
| OrderDetails | Own | Team | Read | Read | Manage | Read | Manage |
| Products | Read | Read | Read | Manage | Read | Read | Manage |
| Categories | Read | Read | Read | Manage | Read | Read | Manage |
| Suppliers | None | None | Read | Manage | None | Read | Manage |
| Employees | Own | Team | Read | None | None | Read | Manage |
| Shippers | None | None | Read | None | Manage | Read | Manage |
| Territories | Assigned | Team | Read | None | None | Read | Manage |
| Regions | Read | Read | Read | None | None | Read | Manage |
| CustomerDemographics | None | None | Read | None | None | Read | Manage |
| CustomerCustomerDemo | None | None | Read | None | None | Read | Manage |
| EmployeeTerritories | Assigned | Team | Read | None | None | Read | Manage |

## Specialized repository method plan

These are candidates derived from the documented schema and role requirements, not implemented methods. Generic CRUD remains the base for single-key entities. Role checks and row-scope decisions must not be added to generic repository methods.

| Entity / candidate operation | Purpose and consumers | Decision |
|---|---|---|
| Customers: `GetByCountry`, `GetByCity`, `GetByRegion` | Filter customer records for leadership/analyst exploration. | Reserve for the reporting/query layer unless a concrete operational caller needs individual filtered records; customer geography summaries belong in analytics. |
| Orders: `GetByCustomerId` | Retrieve customer order history for Sales Rep, Sales Manager, Leadership, Fulfillment, and Analyst use cases. | Needed as a filtered retrieval capability. The application must combine it with employee scope for Sales Rep and team scope for Sales Manager. |
| Orders: `GetByEmployeeId` | Retrieve orders assigned to an employee; essential for Sales Rep isolation and useful for team composition. | Needed. Accept an explicit employee filter; never infer global access from the role. |
| Orders: `GetByDateRange` | Retrieve orders for bounded operational periods. | Useful filtered retrieval, but date-based totals/trends and revenue calculations belong in analytics. |
| Orders: `GetByShipCountry`, `GetByShipperId` | Retrieve shipments by destination or shipper for Fulfillment. | Appropriate filtered retrieval; the schema has `ShipCountry` and `ShipVia`. |
| OrderDetails: `GetByOrderId`, `GetByProductId` | Retrieve order lines for order details, product activity, inventory, and analysis. | Needed filtered retrieval. `OrderDetails` has the composite key `(OrderID, ProductID)`, so generic single-key CRUD is not suitable. |
| Products: `GetByCategoryId`, `GetBySupplierId` | Browse products by category/supplier for Inventory, Leadership, and Analyst. | Useful filtered retrieval; `CategoryID` and `SupplierID` are present. |
| Products: `GetDiscontinued`, `GetActive` | Inventory views based on `Discontinued`. | Supported and useful, but avoid maintaining two opposite operations if one parameterized active/discontinued filter fits the verified stored-procedure convention. |
| Products: `GetLowStock` | Find products whose stock is at/below `ReorderLevel` for Inventory. | Supported by `UnitsInStock` and `ReorderLevel`, but agree on the precise threshold and treatment of discontinued/null stock before implementing. The schema does not define a purchase-order workflow. |
| Suppliers: `GetByCountry`, `GetByCity` | Geographic supplier browsing. | Prefer future reporting filters unless an operational caller is established. |
| Suppliers: `GetSupplierProducts` | List a supplier's products. | Redundant with `Products.GetBySupplierId`; keep the query with Products if needed. |
| Employees: `GetByCountry` | Employee geography exploration. | Not a role-critical operational query; reserve for reporting. |
| Employees: `GetSubordinates` | Resolve manager team scope using `ReportsTo`. | Implemented as recursive descendants for Sales Manager scope; the expected procedure returns all direct and indirect reports, excluding the manager. |
| Employees: `GetEmployeeOrders` | Retrieve employee orders. | Redundant with `Orders.GetByEmployeeId`; keep order queries in Orders. |
| Employees: `GetByTerritoryId` | Find assigned employees. | Prefer `EmployeeTerritories.GetByTerritoryId`, which represents the actual many-to-many relationship. |
| Shippers: `GetShipperOrders` | List orders handled by a shipper. | Redundant with `Orders.GetByShipperId`; keep order queries in Orders. |
| Territories: `GetByRegionId` | List territories in a region. | Supported by `Territories.RegionID`; useful only if a concrete navigation caller needs it. |
| Territories: `GetByEmployeeId` | List employee assignments. | Prefer `EmployeeTerritories.GetByEmployeeId`; avoid duplicate relationship queries. |
| EmployeeTerritories: `GetByEmployeeId`, `GetByTerritoryId` | Resolve assigned territories/employees for Sales Rep, Sales Manager, Leadership, and Analyst. | Needed relationship retrieval. The bridge has composite key `(EmployeeID, TerritoryID)`; generic CRUD cannot handle it. |
| Categories: `GetCategoryProducts` | List products under a category. | Redundant with `Products.GetByCategoryId`. |
| Regions: additional methods | Region-level lookup. | No specialized method identified; generic retrieval is sufficient. |
| CustomerCustomerDemo: composite-key CRUD | Manage customer demographic links. | Implemented for Admin's entity-management permission. It has no update operation because the row consists only of its composite key `(CustomerID, CustomerTypeID)`; replace a link by deleting and adding. |
| CustomerDemographics: additional methods | Retrieve customer demographic types. | No specialized operation identified; generic retrieval is sufficient. |

## Implemented repository interfaces and proposed procedure contracts

The specialized interfaces are additive; generic `IRepository<TEntity, TId>` remains unchanged and continues to provide single-key CRUD. Each specialized repository executes only stored procedures through Dapper, passes cancellation tokens, and returns entity rows. The procedure names and parameters below are proposed contracts based on the `SP_`/table naming pattern; the procedures have not been verified or created.

| Interface and operation | Proposed procedure | Parameters / expected behavior |
|---|---|---|
| `IOrderRepository.GetByCustomerIdAsync` | `dbo.SP_GetOrdersByCustomerId` | `@CustomerId` |
| `IOrderRepository.GetByEmployeeIdAsync` | `dbo.SP_GetOrdersByEmployeeId` | `@EmployeeId` |
| `IOrderRepository.GetByDateRangeAsync` | `dbo.SP_GetOrdersByDateRange` | `@StartDateInclusive`, `@EndDateExclusive`; filter `OrderDate >= start AND OrderDate < end`. The repository rejects an empty or reversed interval. |
| `IOrderRepository.GetByShipCountryAsync` | `dbo.SP_GetOrdersByShipCountry` | `@ShipCountry` |
| `IOrderRepository.GetByShipperIdAsync` | `dbo.SP_GetOrdersByShipperId` | `@ShipperId` |
| `IProductRepository.GetByCategoryIdAsync` | `dbo.SP_GetProductsByCategoryId` | `@CategoryId` |
| `IProductRepository.GetBySupplierIdAsync` | `dbo.SP_GetProductsBySupplierId` | `@SupplierId` |
| `IProductRepository.GetDiscontinuedAsync` | `dbo.SP_GetProductsDiscontinued` | No parameters; discontinued products only. |
| `IProductRepository.GetActiveAsync` | `dbo.SP_GetProductsActive` | No parameters; `Discontinued = 0`. |
| `IProductRepository.GetLowStockAsync` | `dbo.SP_GetProductsLowStock` | No parameters; active products with non-null `UnitsInStock` and `ReorderLevel`, where `UnitsInStock <= ReorderLevel`. |
| `IEmployeeRepository.GetSubordinatesAsync` | `dbo.SP_GetEmployeesByManagerId` | `@ManagerId`; all recursive reports, excluding the manager. |
| `IOrderDetailRepository.GetByKeyAsync` | `dbo.SP_GetOrderDetailsById` | `@OrderId`, `@ProductId` |
| `IOrderDetailRepository.GetAllAsync` | `dbo.SP_GetAllOrderDetails` | No parameters. |
| `IOrderDetailRepository.GetByOrderIdAsync` | `dbo.SP_GetOrderDetailsByOrderId` | `@OrderId` |
| `IOrderDetailRepository.GetByProductIdAsync` | `dbo.SP_GetOrderDetailsByProductId` | `@ProductId` |
| `IOrderDetailRepository.AddAsync` | `dbo.SP_AddOrderDetails` | `@OrderId`, `@ProductId`, `@UnitPrice`, `@Quantity`, `@Discount`; executes without expecting an identity scalar. |
| `IOrderDetailRepository.UpdateAsync` | `dbo.SP_UpdateOrderDetails` | Same parameters as add; expected scalar affected-row count. |
| `IOrderDetailRepository.DeleteAsync` | `dbo.SP_DeleteOrderDetails` | `@OrderId`, `@ProductId`; expected scalar affected-row count. |
| `IEmployeeTerritoryRepository.GetByKeyAsync` | `dbo.SP_GetEmployeeTerritoriesById` | `@EmployeeId`, `@TerritoryId` |
| `IEmployeeTerritoryRepository.GetAllAsync` | `dbo.SP_GetAllEmployeeTerritories` | No parameters. |
| `IEmployeeTerritoryRepository.GetByEmployeeIdAsync` | `dbo.SP_GetEmployeeTerritoriesByEmployeeId` | `@EmployeeId` |
| `IEmployeeTerritoryRepository.GetByTerritoryIdAsync` | `dbo.SP_GetEmployeeTerritoriesByTerritoryId` | `@TerritoryId` |
| `IEmployeeTerritoryRepository.AddAsync` | `dbo.SP_AddEmployeeTerritories` | `@EmployeeId`, `@TerritoryId`; creates an assignment. |
| `IEmployeeTerritoryRepository.DeleteAsync` | `dbo.SP_DeleteEmployeeTerritories` | `@EmployeeId`, `@TerritoryId`; expected scalar affected-row count. |
| `ICustomerCustomerDemoRepository.GetByKeyAsync` | `dbo.SP_GetCustomerCustomerDemosById` | `@CustomerId`, `@CustomerTypeId` |
| `ICustomerCustomerDemoRepository.GetAllAsync` | `dbo.SP_GetAllCustomerCustomerDemos` | No parameters. |
| `ICustomerCustomerDemoRepository.AddAsync` | `dbo.SP_AddCustomerCustomerDemos` | `@CustomerId`, `@CustomerTypeId`; creates a link. |
| `ICustomerCustomerDemoRepository.DeleteAsync` | `dbo.SP_DeleteCustomerCustomerDemos` | `@CustomerId`, `@CustomerTypeId`; expected scalar affected-row count. |

For generic entity results, procedures must alias primary keys to the entity's `Id` property (for example `OrderID AS Id`). Result columns for composite entities must map to their entity properties. Update/delete procedures must return a scalar affected-row count, consistent with the generic repository contract. Composite-key link rows intentionally have add/delete rather than update operations.

## Reporting boundary and database limitations

Keep aggregates out of ordinary entity repositories. Future dedicated reporting queries should cover sales/revenue by period, employee, region and category; order volumes; top products; stock distribution/reorder analysis; fulfillment by country/shipper and time; and customer frequency/value/trends. Revenue calculations need a defined business rule (for example, order line `UnitPrice * Quantity * (1 - Discount)`); do not silently treat `Orders.Freight` or current product prices as order-line revenue.

The documented schema provides:

- Order, required, and shipped dates (`OrderDate`, `RequiredDate`, `ShippedDate`), but no delivery date, delivery status, tracking number, or proof of delivery. Shipping duration can only be approximated with `ShippedDate - OrderDate`, and only where both dates exist.
- `ShipVia` / `ShipperID` and shipping destination fields, but no richer carrier tracking data.
- Product stock, units-on-order, and reorder-level fields, but no purchase-order entities or purchasing workflow.
- Employee manager and territory relationships, but no explicit customer assignment, sales team, or role-membership tables.
- `Customers.Region` and `Employees.Region` are nullable text fields, not foreign keys to `Regions`. Region-based sales reporting must define whether "region" means customer/employee text or an employee's territory region; those are not interchangeable.
- Composite keys for `OrderDetails`, `EmployeeTerritories`, and `CustomerCustomerDemo`; these require composite-key-aware repository contracts if CRUD is later needed.

## Implementation gate

The working tree contains no stored-procedure SQL files, procedure definitions, or established SQL-script directory. The repository interfaces, Dapper implementations, and DI registrations are scaffolding against the proposed contracts above; calls will fail until matching procedures are supplied. No SQL scripts were added, and no existing procedure could be confirmed or inspected. Generic CRUD was left unchanged.

Before runtime use, add or locate the authoritative database scripts and verify each procedure name, parameter list, key aliases, and returned columns against the deployed schema. Keep aggregate reports in a separate reporting/query layer. No services, controllers, endpoints, authentication, or role middleware are implemented here.
