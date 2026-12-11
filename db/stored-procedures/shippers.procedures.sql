-- =============================================================================
-- Shippers stored procedures
-- Table: dbo.Shippers   Key: ShipperID (int, IDENTITY)
-- Generic procedures are called by Repository<TEntity, TId> (api/NorthWind.Infrastructure/Repository.cs).
-- Soft delete: Delete procedures flag the row (IsDeleted/DeletedAt) and every read skips flagged rows.
-- Run db/migrations/001-add-soft-delete.sql first. Safe to re-run (CREATE OR ALTER). Run against NorthWindDb.
-- =============================================================================

CREATE OR ALTER PROCEDURE dbo.SP_GetShippersById
    @ShipperID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ShipperID AS Id,
        CompanyName,
        Phone
    FROM dbo.Shippers
    WHERE ShipperID = @ShipperID
      AND IsDeleted = 0;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetAllShippers
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ShipperID AS Id,
        CompanyName,
        Phone
    FROM dbo.Shippers
    WHERE IsDeleted = 0
    ORDER BY ShipperID;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_AddShippers
    @CompanyName NVARCHAR(40),
    @Phone NVARCHAR(24) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Shippers (CompanyName, Phone)
    VALUES (@CompanyName, @Phone);

    SELECT CAST(SCOPE_IDENTITY() AS INT);
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_UpdateShippers
    @CompanyName NVARCHAR(40),
    @Phone NVARCHAR(24) = NULL,
    @ShipperID INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Shippers
    SET
        CompanyName = @CompanyName,
        Phone = @Phone
    WHERE ShipperID = @ShipperID
      AND IsDeleted = 0;

    SELECT @@ROWCOUNT;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_DeleteShippers
    @ShipperID INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Soft delete: the row stays in the table and is flagged (see db/migrations/001-add-soft-delete.sql).
    UPDATE dbo.Shippers
    SET
        IsDeleted = 1,
        DeletedAt = SYSUTCDATETIME()
    WHERE ShipperID = @ShipperID
      AND IsDeleted = 0;

    SELECT @@ROWCOUNT;
END
GO
