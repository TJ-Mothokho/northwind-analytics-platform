-- =============================================================================
-- CustomerDemographics stored procedures
-- Table: dbo.CustomerDemographics   Key: CustomerTypeID (nchar(10), supplied by the caller)
-- Generic procedures are called by Repository<TEntity, TId> (api/NorthWind.Infrastructure/Repository.cs).
-- The key parameter is named @CustomerDemographicID because Repository derives it from the entity name
-- (CustomerDemographic + "ID"); it maps to the CustomerTypeID column.
-- CustomerDesc is ntext in classic Northwind; the parameter uses nvarchar(max).
-- No controller or service uses this entity yet.
-- Safe to re-run (CREATE OR ALTER). Run against NorthWindDb.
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
    WHERE CustomerTypeID = @CustomerDemographicID;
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
    ORDER BY CustomerTypeID;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_AddCustomerDemographics
    @CustomerDemographicID NVARCHAR(50),
    @CustomerDescription NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.CustomerDemographics (CustomerTypeID, CustomerDesc)
    VALUES (@CustomerDemographicID, @CustomerDescription);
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
    WHERE CustomerTypeID = @CustomerDemographicID;

    SELECT @@ROWCOUNT;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_DeleteCustomerDemographics
    @CustomerDemographicID NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.CustomerDemographics
    WHERE CustomerTypeID = @CustomerDemographicID;

    SELECT @@ROWCOUNT;
END
GO
