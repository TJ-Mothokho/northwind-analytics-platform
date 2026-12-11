-- =============================================================================
-- Order details stored procedures
-- Table: dbo.[Order Details] (classic Northwind name, with a space)   Key: OrderID + ProductID (composite)
-- Called by OrderDetailRepository (api/NorthWind.Infrastructure/Repositories/OrderDetailRepository.cs).
-- Procedure names use "OrderDetails" (no space) as the repository expects.
-- SP_AddOrderDetails revives a soft-deleted line for the same order and product.
-- Soft delete: Delete procedures flag the row (IsDeleted/DeletedAt) and every read skips flagged rows.
-- Run db/migrations/001-add-soft-delete.sql first. Safe to re-run (CREATE OR ALTER). Run against NorthWindDb.
-- =============================================================================

CREATE OR ALTER PROCEDURE dbo.SP_GetOrderDetailsById
    @OrderId INT,
    @ProductId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT OrderID, ProductID, UnitPrice, Quantity, Discount
    FROM dbo.[Order Details]
    WHERE OrderID = @OrderId
      AND ProductID = @ProductId
      AND IsDeleted = 0;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetAllOrderDetails
AS
BEGIN
    SET NOCOUNT ON;

    SELECT OrderID, ProductID, UnitPrice, Quantity, Discount
    FROM dbo.[Order Details]
    WHERE IsDeleted = 0
    ORDER BY OrderID, ProductID;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetOrderDetailsByOrderId
    @OrderId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT OrderID, ProductID, UnitPrice, Quantity, Discount
    FROM dbo.[Order Details]
    WHERE OrderID = @OrderId
      AND IsDeleted = 0
    ORDER BY ProductID;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetOrderDetailsByProductId
    @ProductId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT OrderID, ProductID, UnitPrice, Quantity, Discount
    FROM dbo.[Order Details]
    WHERE ProductID = @ProductId
      AND IsDeleted = 0
    ORDER BY OrderID;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_AddOrderDetails
    @OrderId INT,
    @ProductId INT,
    @UnitPrice MONEY,
    @Quantity SMALLINT,
    @Discount REAL
AS
BEGIN
    SET NOCOUNT ON;

    -- If a soft-deleted row with this key exists, bring it back with the new values;
    -- otherwise insert a new row (a live duplicate still fails on the primary key).
    UPDATE dbo.[Order Details]
    SET
        UnitPrice = @UnitPrice,
        Quantity = @Quantity,
        Discount = @Discount,
        IsDeleted = 0,
        DeletedAt = NULL
    WHERE OrderID = @OrderId
      AND ProductID = @ProductId
      AND IsDeleted = 1;

    IF @@ROWCOUNT = 0
    BEGIN
        INSERT INTO dbo.[Order Details] (OrderID, ProductID, UnitPrice, Quantity, Discount)
        VALUES (@OrderId, @ProductId, @UnitPrice, @Quantity, @Discount);
    END
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_UpdateOrderDetails
    @OrderId INT,
    @ProductId INT,
    @UnitPrice MONEY,
    @Quantity SMALLINT,
    @Discount REAL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.[Order Details]
    SET
        UnitPrice = @UnitPrice,
        Quantity = @Quantity,
        Discount = @Discount
    WHERE OrderID = @OrderId
      AND ProductID = @ProductId
      AND IsDeleted = 0;

    SELECT @@ROWCOUNT;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_DeleteOrderDetails
    @OrderId INT,
    @ProductId INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Soft delete: the row stays in the table and is flagged (see db/migrations/001-add-soft-delete.sql).
    UPDATE dbo.[Order Details]
    SET
        IsDeleted = 1,
        DeletedAt = SYSUTCDATETIME()
    WHERE OrderID = @OrderId
      AND ProductID = @ProductId
      AND IsDeleted = 0;

    SELECT @@ROWCOUNT;
END
GO
