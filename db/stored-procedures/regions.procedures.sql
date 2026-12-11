-- =============================================================================
-- Regions stored procedures
-- Table: dbo.Region (singular table name)   Key: RegionID (int)
-- Generic procedures are called by Repository<TEntity, TId> (api/NorthWind.Infrastructure/Repository.cs).
-- Procedure names use the plural "Regions" because Repository builds them from TableNameConvention
-- (entity Region -> Regions); the underlying table is dbo.Region.
-- RegionDescription is nchar(50), so it is RTRIMmed on the way out.
-- Soft delete: Delete procedures flag the row (IsDeleted/DeletedAt) and every read skips flagged rows.
-- Run db/migrations/001-add-soft-delete.sql first. Safe to re-run (CREATE OR ALTER). Run against NorthWindDb.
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
    WHERE RegionID = @RegionID
      AND IsDeleted = 0;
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
    WHERE IsDeleted = 0
    ORDER BY RegionID;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_AddRegions
    @RegionDescription NCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    -- The sample script defines Region.RegionID WITHOUT IDENTITY; some copies add IDENTITY. Handle both,
    -- and always return the new id as a scalar (the repository expects it for int keys).
    -- The next id is taken from ALL rows, including soft-deleted ones, so an id is never reused.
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
    WHERE RegionID = @RegionID
      AND IsDeleted = 0;

    SELECT @@ROWCOUNT;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_DeleteRegions
    @RegionID INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Soft delete: the row stays in the table and is flagged (see db/migrations/001-add-soft-delete.sql).
    UPDATE dbo.Region
    SET
        IsDeleted = 1,
        DeletedAt = SYSUTCDATETIME()
    WHERE RegionID = @RegionID
      AND IsDeleted = 0;

    SELECT @@ROWCOUNT;
END
GO
