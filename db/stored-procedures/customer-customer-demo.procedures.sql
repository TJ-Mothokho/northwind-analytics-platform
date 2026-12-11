-- =============================================================================
-- Customer / customer demographic link stored procedures
-- Table: dbo.CustomerCustomerDemo   Key: CustomerID + CustomerTypeID (composite)
-- Called by CustomerCustomerDemoRepository (api/NorthWind.Infrastructure/Repositories/CustomerCustomerDemoRepository.cs).
-- Procedure names use "CustomerCustomerDemos" (with an s) because the repository calls them that.
-- SP_AddCustomerCustomerDemos revives a soft-deleted link for the same customer and type.
-- No service or controller uses this repository yet.
-- Soft delete: Delete procedures flag the row (IsDeleted/DeletedAt) and every read skips flagged rows.
-- Run db/migrations/001-add-soft-delete.sql first. Safe to re-run (CREATE OR ALTER). Run against NorthWindDb.
-- =============================================================================

CREATE OR ALTER PROCEDURE dbo.SP_GetCustomerCustomerDemosById
    @CustomerId NVARCHAR(50),
    @CustomerTypeId NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CustomerID, RTRIM(CustomerTypeID) AS CustomerTypeID
    FROM dbo.CustomerCustomerDemo
    WHERE CustomerID = @CustomerId
      AND CustomerTypeID = @CustomerTypeId
      AND IsDeleted = 0;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetAllCustomerCustomerDemos
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CustomerID, RTRIM(CustomerTypeID) AS CustomerTypeID
    FROM dbo.CustomerCustomerDemo
    WHERE IsDeleted = 0
    ORDER BY CustomerID, CustomerTypeID;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_AddCustomerCustomerDemos
    @CustomerId NCHAR(5),
    @CustomerTypeId NCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    -- If a soft-deleted row with this key exists, bring it back with the new values;
    -- otherwise insert a new row (a live duplicate still fails on the primary key).
    UPDATE dbo.CustomerCustomerDemo
    SET
        IsDeleted = 0,
        DeletedAt = NULL
    WHERE CustomerID = @CustomerId
      AND CustomerTypeID = @CustomerTypeId
      AND IsDeleted = 1;

    IF @@ROWCOUNT = 0
    BEGIN
        INSERT INTO dbo.CustomerCustomerDemo (CustomerID, CustomerTypeID)
        VALUES (@CustomerId, @CustomerTypeId);
    END
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_DeleteCustomerCustomerDemos
    @CustomerId NVARCHAR(50),
    @CustomerTypeId NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    -- Soft delete: the row stays in the table and is flagged (see db/migrations/001-add-soft-delete.sql).
    UPDATE dbo.CustomerCustomerDemo
    SET
        IsDeleted = 1,
        DeletedAt = SYSUTCDATETIME()
    WHERE CustomerID = @CustomerId
      AND CustomerTypeID = @CustomerTypeId
      AND IsDeleted = 0;

    SELECT @@ROWCOUNT;
END
GO
