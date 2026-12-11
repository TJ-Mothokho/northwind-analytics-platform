# Web API

## Current architecture audit

- The API targets .NET 10 and is divided into `NorthWind.API`, `NorthWind.Application`, `NorthWind.Domain`, and `NorthWind.Infrastructure`.
- `IRepository<TEntity, TId>` and `Repository<TEntity, TId>` provide asynchronous generic CRUD through Dapper stored-procedure calls. Infrastructure creates SQL Server connections through `IDbConnectionFactory`; the repository passes cancellation tokens to Dapper.
- The generic procedure convention is documented in `NorthWind.Infrastructure/Repository.cs`: `dbo.SP_Get{Table}ById`, `dbo.SP_GetAll{Table}`, `dbo.SP_Add{Table}`, `dbo.SP_Update{Table}`, and `dbo.SP_Delete{Table}`. The corresponding key parameter is `@{KeyName}`.
- `db/README.md` documents the Northwind tables and relationships, but this repository currently has no SQL procedure scripts or established SQL-script directory/convention. No specialized repository methods or reporting-query layer exist.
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
- Employees have a nullable self-reference `ReportsTo`, and employees are assigned territories through `EmployeeTerritories`. A manager's team can be derived from the reporting tree; define whether team scope includes only direct reports or all descendants before implementing it. The schema has no separate sales-team entity.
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
| Employees: `GetSubordinates` | Resolve manager team scope using `ReportsTo`. | Needed for Sales Manager scope. Define direct vs recursive descendants; likely a recursive reporting query and should return the employee rows needed by the application. |
| Employees: `GetEmployeeOrders` | Retrieve employee orders. | Redundant with `Orders.GetByEmployeeId`; keep order queries in Orders. |
| Employees: `GetByTerritoryId` | Find assigned employees. | Prefer `EmployeeTerritories.GetByTerritoryId`, which represents the actual many-to-many relationship. |
| Shippers: `GetShipperOrders` | List orders handled by a shipper. | Redundant with `Orders.GetByShipperId`; keep order queries in Orders. |
| Territories: `GetByRegionId` | List territories in a region. | Supported by `Territories.RegionID`; useful only if a concrete navigation caller needs it. |
| Territories: `GetByEmployeeId` | List employee assignments. | Prefer `EmployeeTerritories.GetByEmployeeId`; avoid duplicate relationship queries. |
| EmployeeTerritories: `GetByEmployeeId`, `GetByTerritoryId` | Resolve assigned territories/employees for Sales Rep, Sales Manager, Leadership, and Analyst. | Needed relationship retrieval. The bridge has composite key `(EmployeeID, TerritoryID)`; generic CRUD cannot handle it. |
| Categories: `GetCategoryProducts` | List products under a category. | Redundant with `Products.GetByCategoryId`. |
| Regions: additional methods | Region-level lookup. | No specialized method identified; generic retrieval is sufficient. |
| CustomerCustomerDemo: filtered relationship lookup | Retrieve customer demographic links. | No current role workflow requires it; if later needed, account for composite key `(CustomerID, CustomerTypeID)`. |
| CustomerDemographics: additional methods | Retrieve customer demographic types. | No specialized operation identified; generic retrieval is sufficient. |

All specialized method candidates remain blocked from implementation until their stored-procedure contracts can be verified.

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

The working tree contains no stored-procedure SQL files, procedure definitions, or established SQL-script directory. Consequently, this audit could not establish whether any specialized procedure already exists, inspect its SQL/parameters/result columns, or add scripts following a project convention. No specialized repository methods or procedures were added: inventing their names or contracts would violate the stored-procedure requirements above. Generic CRUD was left unchanged.

Before implementing the specialized repositories, add or locate the authoritative database scripts and verify each procedure name, parameter list, key aliases, and returned columns against the deployed schema. Then implement only the approved filtered entity retrieval methods; keep aggregate reports in a separate reporting/query layer. No services, controllers, endpoints, authentication, or role middleware are implemented here.
