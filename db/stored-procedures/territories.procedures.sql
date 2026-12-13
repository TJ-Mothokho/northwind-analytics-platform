-- =============================================================================
-- Territories stored procedures
-- Table: dbo.Territories   Key: TerritoryID (nvarchar(20), supplied by the caller)
-- Generic procedures are called by Repository<TEntity, TId> (api/NorthWind.Infrastructure/Repository.cs).
-- TerritoryDescription is nchar(50), so it is RTRIMmed on the way out.
-- SP_AddTerritories revives a soft-deleted territory that has the same id.
-- Soft delete: Delete procedures flag the row (IsDeleted/DeletedAt) and every read skips flagged rows.
-- Run db/migrations/001-add-soft-delete.sql first. Safe to re-run (CREATE OR ALTER). Run against NorthWindDb.
-- =============================================================================

CREATE OR ALTER PROCEDURE dbo.SP_GetTerritoriesById
    @TerritoryID NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        TerritoryID AS Id,
        RTRIM(TerritoryDescription) AS TerritoryDescription,
        RegionID AS RegionId
    FROM dbo.Territories
    WHERE TerritoryID = @TerritoryID
      AND IsDeleted = 0;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetAllTerritories
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        TerritoryID AS Id,
        RTRIM(TerritoryDescription) AS TerritoryDescription,
        RegionID AS RegionId
    FROM dbo.Territories
    WHERE IsDeleted = 0
    ORDER BY TerritoryID;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_AddTerritories
    @TerritoryID NVARCHAR(50),
    @TerritoryDescription NCHAR(50),
    @RegionId INT
AS
BEGIN
    SET NOCOUNT ON;

    -- If a soft-deleted row with this key exists, bring it back with the new values;
    -- otherwise insert a new row (a live duplicate still fails on the primary key).
    UPDATE dbo.Territories
    SET
        TerritoryDescription = @TerritoryDescription,
        RegionID = @RegionId,
        IsDeleted = 0,
        DeletedAt = NULL
    WHERE TerritoryID = @TerritoryID
      AND IsDeleted = 1;

    IF @@ROWCOUNT = 0
    BEGIN
        INSERT INTO dbo.Territories (TerritoryID, TerritoryDescription, RegionID)
        VALUES (@TerritoryID, @TerritoryDescription, @RegionId);
    END
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_UpdateTerritories
    @TerritoryDescription NCHAR(50),
    @RegionId INT,
    @TerritoryID NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Territories
    SET
        TerritoryDescription = @TerritoryDescription,
        RegionID = @RegionId
    WHERE TerritoryID = @TerritoryID
      AND IsDeleted = 0;

    SELECT @@ROWCOUNT;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_DeleteTerritories
    @TerritoryID NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    -- Soft delete: the row stays in the table and is flagged (see db/migrations/001-add-soft-delete.sql).
    UPDATE dbo.Territories
    SET
        IsDeleted = 1,
        DeletedAt = SYSUTCDATETIME()
    WHERE TerritoryID = @TerritoryID
      AND IsDeleted = 0;

    SELECT @@ROWCOUNT;
END
GO
