-- =============================================================================
-- Categories stored procedures
-- Table: dbo.Categories   Key: CategoryID (int, IDENTITY)
-- Generic procedures are called by Repository<TEntity, TId> (api/NorthWind.Infrastructure/Repository.cs).
-- Description is ntext and Picture is image in classic Northwind; parameters use (n)varchar(max) because
-- ntext/image are not allowed as procedure parameter types.
-- Soft delete: Delete procedures flag the row (IsDeleted/DeletedAt) and every read skips flagged rows.
-- Run db/migrations/001-add-soft-delete.sql first. Safe to re-run (CREATE OR ALTER). Run against NorthWindDb.
-- =============================================================================

CREATE OR ALTER PROCEDURE dbo.SP_GetCategoriesById
    @CategoryID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CategoryID AS Id,
        CategoryName,
        Description,
        Picture
    FROM dbo.Categories
    WHERE CategoryID = @CategoryID
      AND IsDeleted = 0;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetAllCategories
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CategoryID AS Id,
        CategoryName,
        Description,
        Picture
    FROM dbo.Categories
    WHERE IsDeleted = 0
    ORDER BY CategoryID;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_AddCategories
    @CategoryName NVARCHAR(15),
    @Description NVARCHAR(MAX) = NULL,
    @Picture VARBINARY(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Categories (CategoryName, Description, Picture)
    VALUES (@CategoryName, @Description, @Picture);

    SELECT CAST(SCOPE_IDENTITY() AS INT);
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_UpdateCategories
    @CategoryName NVARCHAR(15),
    @Description NVARCHAR(MAX) = NULL,
    @Picture VARBINARY(MAX) = NULL,
    @CategoryID INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Categories
    SET
        CategoryName = @CategoryName,
        Description = @Description,
        Picture = @Picture
    WHERE CategoryID = @CategoryID
      AND IsDeleted = 0;

    SELECT @@ROWCOUNT;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_DeleteCategories
    @CategoryID INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Soft delete: the row stays in the table and is flagged (see db/migrations/001-add-soft-delete.sql).
    UPDATE dbo.Categories
    SET
        IsDeleted = 1,
        DeletedAt = SYSUTCDATETIME()
    WHERE CategoryID = @CategoryID
      AND IsDeleted = 0;

    SELECT @@ROWCOUNT;
END
GO
