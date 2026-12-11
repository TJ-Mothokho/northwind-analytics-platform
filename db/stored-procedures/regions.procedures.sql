-- =============================================================================
-- Regions stored procedures
-- Table: dbo.Region (singular table name)   Key: RegionID (int)
-- Generic procedures are called by Repository<TEntity, TId> (api/NorthWind.Infrastructure/Repository.cs).
-- Procedure names use the plural "Regions" because Repository builds them from TableNameConvention
-- (entity Region -> Regions); the underlying table is dbo.Region.
-- RegionDescription is nchar(50), so it is RTRIMmed on the way out.
-- Safe to re-run (CREATE OR ALTER). Run against NorthWindDb.
-- =============================================================================

CREATE OR ALTER PROCEDURE dbo.SP_GetRegionsById
    @RegionID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        RegionID AS Id,
        RTRIM(RegionDescription) AS RegionDescription
    FROM dbo.Region
    WHERE RegionID = @RegionID;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetAllRegions
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        RegionID AS Id,
        RTRIM(RegionDescription) AS RegionDescription
    FROM dbo.Region
    ORDER BY RegionID;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_AddRegions
    @RegionDescription NCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    -- Classic Northwind defines Region.RegionID WITHOUT IDENTITY; some copies add IDENTITY.
    -- Handle both, and always return the new id as a scalar (the repository expects it for int keys).
    SET XACT_ABORT ON;

    IF COLUMNPROPERTY(OBJECT_ID(N'dbo.Region'), N'RegionID', 'IsIdentity') = 1
    BEGIN
        INSERT INTO dbo.Region (RegionDescription)
        VALUES (@RegionDescription);

        SELECT CAST(SCOPE_IDENTITY() AS INT);
    END
    ELSE
    BEGIN
        BEGIN TRANSACTION;

        DECLARE @NewRegionID INT =
        (
            SELECT ISNULL(MAX(RegionID), 0) + 1
            FROM dbo.Region WITH (UPDLOCK, HOLDLOCK)
        );

        INSERT INTO dbo.Region (RegionID, RegionDescription)
        VALUES (@NewRegionID, @RegionDescription);

        COMMIT TRANSACTION;

        SELECT @NewRegionID;
    END
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_UpdateRegions
    @RegionDescription NCHAR(50),
    @RegionID INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Region
    SET
        RegionDescription = @RegionDescription
    WHERE RegionID = @RegionID;

    SELECT @@ROWCOUNT;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_DeleteRegions
    @RegionID INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Region
    WHERE RegionID = @RegionID;

    SELECT @@ROWCOUNT;
END
GO
