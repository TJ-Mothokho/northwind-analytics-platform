-- =============================================================================
-- Shippers stored procedures
-- Table: dbo.Shippers   Key: ShipperID (int, IDENTITY)
-- Generic procedures are called by Repository<TEntity, TId> (api/NorthWind.Infrastructure/Repository.cs).
-- Safe to re-run (CREATE OR ALTER). Run against NorthWindDb.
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
    WHERE ShipperID = @ShipperID;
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
    WHERE ShipperID = @ShipperID;

    SELECT @@ROWCOUNT;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_DeleteShippers
    @ShipperID INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Shippers
    WHERE ShipperID = @ShipperID;

    SELECT @@ROWCOUNT;
END
GO
