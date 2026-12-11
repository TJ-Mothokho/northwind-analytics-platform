-- =============================================================================
-- Territories stored procedures
-- Table: dbo.Territories   Key: TerritoryID (nvarchar(20), supplied by the caller)
-- Generic procedures are called by Repository<TEntity, TId> (api/NorthWind.Infrastructure/Repository.cs).
-- TerritoryDescription is nchar(50), so it is RTRIMmed on the way out.
-- Safe to re-run (CREATE OR ALTER). Run against NorthWindDb.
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
    WHERE TerritoryID = @TerritoryID;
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

    INSERT INTO dbo.Territories (TerritoryID, TerritoryDescription, RegionID)
    VALUES (@TerritoryID, @TerritoryDescription, @RegionId);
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
    WHERE TerritoryID = @TerritoryID;

    SELECT @@ROWCOUNT;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_DeleteTerritories
    @TerritoryID NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Territories
    WHERE TerritoryID = @TerritoryID;

    SELECT @@ROWCOUNT;
END
GO
