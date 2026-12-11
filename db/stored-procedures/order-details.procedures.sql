-- =============================================================================
-- Order details stored procedures
-- Table: dbo.[Order Details] (classic Northwind name, with a space)   Key: OrderID + ProductID (composite)
-- Called by OrderDetailRepository (api/NorthWind.Infrastructure/Repositories/OrderDetailRepository.cs).
-- Procedure names use "OrderDetails" (no space) as the repository expects.
-- Safe to re-run (CREATE OR ALTER). Run against NorthWindDb.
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
      AND ProductID = @ProductId;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetAllOrderDetails
AS
BEGIN
    SET NOCOUNT ON;

    SELECT OrderID, ProductID, UnitPrice, Quantity, Discount
    FROM dbo.[Order Details]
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

    INSERT INTO dbo.[Order Details] (OrderID, ProductID, UnitPrice, Quantity, Discount)
    VALUES (@OrderId, @ProductId, @UnitPrice, @Quantity, @Discount);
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
      AND ProductID = @ProductId;

    SELECT @@ROWCOUNT;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_DeleteOrderDetails
    @OrderId INT,
    @ProductId INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.[Order Details]
    WHERE OrderID = @OrderId
      AND ProductID = @ProductId;

    SELECT @@ROWCOUNT;
END
GO
