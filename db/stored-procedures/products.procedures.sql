-- =============================================================================
-- Products stored procedures
-- Table: dbo.Products   Key: ProductID (int, IDENTITY)
-- Generic procedures are called by Repository<TEntity, TId> (api/NorthWind.Infrastructure/Repository.cs).
-- The By... procedures are called by ProductRepository (api/NorthWind.Infrastructure/Repositories/ProductRepository.cs).
-- "Active"/"Discontinued" are the business flag Products.Discontinued, separate from soft delete.
-- SP_GetProductsLowStock uses the same rule as AnalyticsService.GetLowStockAsync:
-- UnitsInStock <= ReorderLevel, both present, and the product is not discontinued.
-- Soft delete: Delete procedures flag the row (IsDeleted/DeletedAt) and every read skips flagged rows.
-- Run db/migrations/001-add-soft-delete.sql first. Safe to re-run (CREATE OR ALTER). Run against NorthWindDb.
-- =============================================================================

CREATE OR ALTER PROCEDURE dbo.SP_GetProductsById
    @ProductID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ProductID AS Id,
        ProductName,
        SupplierID AS SupplierId,
        CategoryID AS CategoryId,
        QuantityPerUnit,
        UnitPrice,
        UnitsInStock,
        UnitsOnOrder,
        ReorderLevel,
        Discontinued
    FROM dbo.Products
    WHERE ProductID = @ProductID
      AND IsDeleted = 0;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetAllProducts
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ProductID AS Id,
        ProductName,
        SupplierID AS SupplierId,
        CategoryID AS CategoryId,
        QuantityPerUnit,
        UnitPrice,
        UnitsInStock,
        UnitsOnOrder,
        ReorderLevel,
        Discontinued
    FROM dbo.Products
    WHERE IsDeleted = 0
    ORDER BY ProductID;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_AddProducts
    @ProductName NVARCHAR(40),
    @SupplierId INT = NULL,
    @CategoryId INT = NULL,
    @QuantityPerUnit NVARCHAR(20) = NULL,
    @UnitPrice MONEY = NULL,
    @UnitsInStock SMALLINT = NULL,
    @UnitsOnOrder SMALLINT = NULL,
    @ReorderLevel SMALLINT = NULL,
    @Discontinued BIT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Products (ProductName, SupplierID, CategoryID, QuantityPerUnit, UnitPrice, UnitsInStock, UnitsOnOrder, ReorderLevel, Discontinued)
    VALUES (@ProductName, @SupplierId, @CategoryId, @QuantityPerUnit, @UnitPrice, @UnitsInStock, @UnitsOnOrder, @ReorderLevel, @Discontinued);

    SELECT CAST(SCOPE_IDENTITY() AS INT);
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_UpdateProducts
    @ProductName NVARCHAR(40),
    @SupplierId INT = NULL,
    @CategoryId INT = NULL,
    @QuantityPerUnit NVARCHAR(20) = NULL,
    @UnitPrice MONEY = NULL,
    @UnitsInStock SMALLINT = NULL,
    @UnitsOnOrder SMALLINT = NULL,
    @ReorderLevel SMALLINT = NULL,
    @Discontinued BIT,
    @ProductID INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Products
    SET
        ProductName = @ProductName,
        SupplierID = @SupplierId,
        CategoryID = @CategoryId,
        QuantityPerUnit = @QuantityPerUnit,
        UnitPrice = @UnitPrice,
        UnitsInStock = @UnitsInStock,
        UnitsOnOrder = @UnitsOnOrder,
        ReorderLevel = @ReorderLevel,
        Discontinued = @Discontinued
    WHERE ProductID = @ProductID
      AND IsDeleted = 0;

    SELECT @@ROWCOUNT;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_DeleteProducts
    @ProductID INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Soft delete: the row stays in the table and is flagged (see db/migrations/001-add-soft-delete.sql).
    UPDATE dbo.Products
    SET
        IsDeleted = 1,
        DeletedAt = SYSUTCDATETIME()
    WHERE ProductID = @ProductID
      AND IsDeleted = 0;

    SELECT @@ROWCOUNT;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetProductsByCategoryId
    @CategoryId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ProductID AS Id,
        ProductName,
        SupplierID AS SupplierId,
        CategoryID AS CategoryId,
        QuantityPerUnit,
        UnitPrice,
        UnitsInStock,
        UnitsOnOrder,
        ReorderLevel,
        Discontinued
    FROM dbo.Products
    WHERE CategoryID = @CategoryId
      AND IsDeleted = 0
    ORDER BY ProductID;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetProductsBySupplierId
    @SupplierId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ProductID AS Id,
        ProductName,
        SupplierID AS SupplierId,
        CategoryID AS CategoryId,
        QuantityPerUnit,
        UnitPrice,
        UnitsInStock,
        UnitsOnOrder,
        ReorderLevel,
        Discontinued
    FROM dbo.Products
    WHERE SupplierID = @SupplierId
      AND IsDeleted = 0
    ORDER BY ProductID;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetProductsDiscontinued
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ProductID AS Id,
        ProductName,
        SupplierID AS SupplierId,
        CategoryID AS CategoryId,
        QuantityPerUnit,
        UnitPrice,
        UnitsInStock,
        UnitsOnOrder,
        ReorderLevel,
        Discontinued
    FROM dbo.Products
    WHERE Discontinued = 1
      AND IsDeleted = 0
    ORDER BY ProductID;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetProductsActive
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ProductID AS Id,
        ProductName,
        SupplierID AS SupplierId,
        CategoryID AS CategoryId,
        QuantityPerUnit,
        UnitPrice,
        UnitsInStock,
        UnitsOnOrder,
        ReorderLevel,
        Discontinued
    FROM dbo.Products
    WHERE Discontinued = 0
      AND IsDeleted = 0
    ORDER BY ProductID;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetProductsLowStock
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ProductID AS Id,
        ProductName,
        SupplierID AS SupplierId,
        CategoryID AS CategoryId,
        QuantityPerUnit,
        UnitPrice,
        UnitsInStock,
        UnitsOnOrder,
        ReorderLevel,
        Discontinued
    FROM dbo.Products
    WHERE UnitsInStock IS NOT NULL
      AND ReorderLevel IS NOT NULL
      AND UnitsInStock <= ReorderLevel
      AND Discontinued = 0
      AND IsDeleted = 0
    ORDER BY UnitsInStock, ProductID;
END
GO
