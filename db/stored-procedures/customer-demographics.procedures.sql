-- =============================================================================
-- CustomerDemographics stored procedures
-- Table: dbo.CustomerDemographics   Key: CustomerTypeID (nchar(10), supplied by the caller)
-- Generic procedures are called by Repository<TEntity, TId> (api/NorthWind.Infrastructure/Repository.cs).
-- The key parameter is named @CustomerDemographicID because Repository derives it from the entity name
-- (CustomerDemographic + "ID"); it maps to the CustomerTypeID column.
-- CustomerDesc is ntext in classic Northwind; the parameter uses nvarchar(max).
-- No controller or service uses this entity yet.
-- Soft delete: Delete procedures flag the row (IsDeleted/DeletedAt) and every read skips flagged rows.
-- Run db/migrations/001-add-soft-delete.sql first. Safe to re-run (CREATE OR ALTER). Run against NorthWindDb.
-- =============================================================================

CREATE OR ALTER PROCEDURE dbo.SP_GetCustomerDemographicsById
    @CustomerDemographicID NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        RTRIM(CustomerTypeID) AS Id,
        CustomerDesc AS CustomerDescription
    FROM dbo.CustomerDemographics
    WHERE CustomerTypeID = @CustomerDemographicID
      AND IsDeleted = 0;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetAllCustomerDemographics
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        RTRIM(CustomerTypeID) AS Id,
        CustomerDesc AS CustomerDescription
    FROM dbo.CustomerDemographics
    WHERE IsDeleted = 0
    ORDER BY CustomerTypeID;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_AddCustomerDemographics
    @CustomerDemographicID NVARCHAR(50),
    @CustomerDescription NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- If a soft-deleted row with this key exists, bring it back with the new values;
    -- otherwise insert a new row (a live duplicate still fails on the primary key).
    UPDATE dbo.CustomerDemographics
    SET
        CustomerDesc = @CustomerDescription,
        IsDeleted = 0,
        DeletedAt = NULL
    WHERE CustomerTypeID = @CustomerDemographicID
      AND IsDeleted = 1;

    IF @@ROWCOUNT = 0
    BEGIN
        INSERT INTO dbo.CustomerDemographics (CustomerTypeID, CustomerDesc)
        VALUES (@CustomerDemographicID, @CustomerDescription);
    END
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_UpdateCustomerDemographics
    @CustomerDescription NVARCHAR(MAX) = NULL,
    @CustomerDemographicID NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.CustomerDemographics
    SET
        CustomerDesc = @CustomerDescription
    WHERE CustomerTypeID = @CustomerDemographicID
      AND IsDeleted = 0;

    SELECT @@ROWCOUNT;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_DeleteCustomerDemographics
    @CustomerDemographicID NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    -- Soft delete: the row stays in the table and is flagged (see db/migrations/001-add-soft-delete.sql).
    UPDATE dbo.CustomerDemographics
    SET
        IsDeleted = 1,
        DeletedAt = SYSUTCDATETIME()
    WHERE CustomerTypeID = @CustomerDemographicID
      AND IsDeleted = 0;

    SELECT @@ROWCOUNT;
END
GO
