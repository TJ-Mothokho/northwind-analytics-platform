-- =============================================================================
-- Orders stored procedures
-- Table: dbo.Orders   Key: OrderID (int, IDENTITY)
-- Generic procedures are called by Repository<TEntity, TId> (api/NorthWind.Infrastructure/Repository.cs).
-- The By... procedures are called by OrderRepository (api/NorthWind.Infrastructure/Repositories/OrderRepository.cs).
-- SP_GetOrdersByDateRange uses an inclusive start and an exclusive end, matching DateRangeDto.
-- SP_GetOrdersByShipperId filters on Orders.ShipVia (the shipper foreign key).
-- SP_DeleteOrders also deletes the order lines ([Order Details]) in one transaction.
-- Safe to re-run (CREATE OR ALTER). Run against NorthWindDb.
-- =============================================================================

CREATE OR ALTER PROCEDURE dbo.SP_GetOrdersById
    @OrderID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        OrderID AS Id,
        CustomerID AS CustomerId,
        EmployeeID AS EmployeeId,
        OrderDate,
        RequiredDate,
        ShippedDate,
        ShipVia,
        Freight,
        ShipName,
        ShipAddress,
        ShipCity,
        ShipRegion,
        ShipPostalCode,
        ShipCountry
    FROM dbo.Orders
    WHERE OrderID = @OrderID;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetAllOrders
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        OrderID AS Id,
        CustomerID AS CustomerId,
        EmployeeID AS EmployeeId,
        OrderDate,
        RequiredDate,
        ShippedDate,
        ShipVia,
        Freight,
        ShipName,
        ShipAddress,
        ShipCity,
        ShipRegion,
        ShipPostalCode,
        ShipCountry
    FROM dbo.Orders
    ORDER BY OrderID;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_AddOrders
    @CustomerId NCHAR(5) = NULL,
    @EmployeeId INT = NULL,
    @OrderDate DATETIME = NULL,
    @RequiredDate DATETIME = NULL,
    @ShippedDate DATETIME = NULL,
    @ShipVia INT = NULL,
    @Freight MONEY = NULL,
    @ShipName NVARCHAR(40) = NULL,
    @ShipAddress NVARCHAR(60) = NULL,
    @ShipCity NVARCHAR(15) = NULL,
    @ShipRegion NVARCHAR(15) = NULL,
    @ShipPostalCode NVARCHAR(10) = NULL,
    @ShipCountry NVARCHAR(15) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Orders (CustomerID, EmployeeID, OrderDate, RequiredDate, ShippedDate, ShipVia, Freight, ShipName, ShipAddress, ShipCity, ShipRegion, ShipPostalCode, ShipCountry)
    VALUES (@CustomerId, @EmployeeId, @OrderDate, @RequiredDate, @ShippedDate, @ShipVia, @Freight, @ShipName, @ShipAddress, @ShipCity, @ShipRegion, @ShipPostalCode, @ShipCountry);

    SELECT CAST(SCOPE_IDENTITY() AS INT);
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_UpdateOrders
    @CustomerId NCHAR(5) = NULL,
    @EmployeeId INT = NULL,
    @OrderDate DATETIME = NULL,
    @RequiredDate DATETIME = NULL,
    @ShippedDate DATETIME = NULL,
    @ShipVia INT = NULL,
    @Freight MONEY = NULL,
    @ShipName NVARCHAR(40) = NULL,
    @ShipAddress NVARCHAR(60) = NULL,
    @ShipCity NVARCHAR(15) = NULL,
    @ShipRegion NVARCHAR(15) = NULL,
    @ShipPostalCode NVARCHAR(10) = NULL,
    @ShipCountry NVARCHAR(15) = NULL,
    @OrderID INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Orders
    SET
        CustomerID = @CustomerId,
        EmployeeID = @EmployeeId,
        OrderDate = @OrderDate,
        RequiredDate = @RequiredDate,
        ShippedDate = @ShippedDate,
        ShipVia = @ShipVia,
        Freight = @Freight,
        ShipName = @ShipName,
        ShipAddress = @ShipAddress,
        ShipCity = @ShipCity,
        ShipRegion = @ShipRegion,
        ShipPostalCode = @ShipPostalCode,
        ShipCountry = @ShipCountry
    WHERE OrderID = @OrderID;

    SELECT @@ROWCOUNT;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_DeleteOrders
    @OrderID INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    -- The API has no step that removes an order's lines first, and the foreign key would block the delete,
    -- so the lines are removed here, in the same transaction.
    BEGIN TRANSACTION;

    DELETE FROM dbo.[Order Details]
    WHERE OrderID = @OrderID;

    DELETE FROM dbo.Orders
    WHERE OrderID = @OrderID;

    DECLARE @RowsAffected INT = @@ROWCOUNT;

    COMMIT TRANSACTION;

    SELECT @RowsAffected;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetOrdersByCustomerId
    @CustomerId NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        OrderID AS Id,
        CustomerID AS CustomerId,
        EmployeeID AS EmployeeId,
        OrderDate,
        RequiredDate,
        ShippedDate,
        ShipVia,
        Freight,
        ShipName,
        ShipAddress,
        ShipCity,
        ShipRegion,
        ShipPostalCode,
        ShipCountry
    FROM dbo.Orders
    WHERE CustomerID = @CustomerId
    ORDER BY OrderDate, OrderID;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetOrdersByEmployeeId
    @EmployeeId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        OrderID AS Id,
        CustomerID AS CustomerId,
        EmployeeID AS EmployeeId,
        OrderDate,
        RequiredDate,
        ShippedDate,
        ShipVia,
        Freight,
        ShipName,
        ShipAddress,
        ShipCity,
        ShipRegion,
        ShipPostalCode,
        ShipCountry
    FROM dbo.Orders
    WHERE EmployeeID = @EmployeeId
    ORDER BY OrderDate, OrderID;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetOrdersByDateRange
    @StartDateInclusive DATETIME,
    @EndDateExclusive DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        OrderID AS Id,
        CustomerID AS CustomerId,
        EmployeeID AS EmployeeId,
        OrderDate,
        RequiredDate,
        ShippedDate,
        ShipVia,
        Freight,
        ShipName,
        ShipAddress,
        ShipCity,
        ShipRegion,
        ShipPostalCode,
        ShipCountry
    FROM dbo.Orders
    WHERE OrderDate >= @StartDateInclusive
      AND OrderDate < @EndDateExclusive
    ORDER BY OrderDate, OrderID;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetOrdersByShipCountry
    @ShipCountry NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        OrderID AS Id,
        CustomerID AS CustomerId,
        EmployeeID AS EmployeeId,
        OrderDate,
        RequiredDate,
        ShippedDate,
        ShipVia,
        Freight,
        ShipName,
        ShipAddress,
        ShipCity,
        ShipRegion,
        ShipPostalCode,
        ShipCountry
    FROM dbo.Orders
    WHERE ShipCountry = @ShipCountry
    ORDER BY OrderDate, OrderID;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetOrdersByShipperId
    @ShipperId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        OrderID AS Id,
        CustomerID AS CustomerId,
        EmployeeID AS EmployeeId,
        OrderDate,
        RequiredDate,
        ShippedDate,
        ShipVia,
        Freight,
        ShipName,
        ShipAddress,
        ShipCity,
        ShipRegion,
        ShipPostalCode,
        ShipCountry
    FROM dbo.Orders
    WHERE ShipVia = @ShipperId
    ORDER BY OrderDate, OrderID;
END
GO
