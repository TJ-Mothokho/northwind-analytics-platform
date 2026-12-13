-- =============================================================================
-- Customers stored procedures
-- Table: dbo.Customers   Key: CustomerID (nchar(5), supplied by the caller)
-- Generic procedures are called by Repository<TEntity, TId> (api/NorthWind.Infrastructure/Repository.cs).
-- The key parameter is NVARCHAR(50), wider than the column, so an over-long id from the route finds nothing
-- instead of being silently truncated to a different customer id.
-- SP_AddCustomers revives a soft-deleted customer that has the same id.
-- Soft delete: Delete procedures flag the row (IsDeleted/DeletedAt) and every read skips flagged rows.
-- Run db/migrations/001-add-soft-delete.sql first. Safe to re-run (CREATE OR ALTER). Run against NorthWindDb.
-- =============================================================================

CREATE OR ALTER PROCEDURE dbo.SP_GetCustomersById
    @CustomerID NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CustomerID AS Id,
        CompanyName,
        ContactName,
        ContactTitle,
        Address,
        City,
        Region,
        PostalCode,
        Country,
        Phone,
        Fax
    FROM dbo.Customers
    WHERE CustomerID = @CustomerID
      AND IsDeleted = 0;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetAllCustomers
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CustomerID AS Id,
        CompanyName,
        ContactName,
        ContactTitle,
        Address,
        City,
        Region,
        PostalCode,
        Country,
        Phone,
        Fax
    FROM dbo.Customers
    WHERE IsDeleted = 0
    ORDER BY CustomerID;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_AddCustomers
    @CustomerID NVARCHAR(50),
    @CompanyName NVARCHAR(40),
    @ContactName NVARCHAR(30) = NULL,
    @ContactTitle NVARCHAR(30) = NULL,
    @Address NVARCHAR(60) = NULL,
    @City NVARCHAR(15) = NULL,
    @Region NVARCHAR(15) = NULL,
    @PostalCode NVARCHAR(10) = NULL,
    @Country NVARCHAR(15) = NULL,
    @Phone NVARCHAR(24) = NULL,
    @Fax NVARCHAR(24) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- If a soft-deleted row with this key exists, bring it back with the new values;
    -- otherwise insert a new row (a live duplicate still fails on the primary key).
    UPDATE dbo.Customers
    SET
        CompanyName = @CompanyName,
        ContactName = @ContactName,
        ContactTitle = @ContactTitle,
        Address = @Address,
        City = @City,
        Region = @Region,
        PostalCode = @PostalCode,
        Country = @Country,
        Phone = @Phone,
        Fax = @Fax,
        IsDeleted = 0,
        DeletedAt = NULL
    WHERE CustomerID = @CustomerID
      AND IsDeleted = 1;

    IF @@ROWCOUNT = 0
    BEGIN
        INSERT INTO dbo.Customers (CustomerID, CompanyName, ContactName, ContactTitle, Address, City, Region, PostalCode, Country, Phone, Fax)
        VALUES (@CustomerID, @CompanyName, @ContactName, @ContactTitle, @Address, @City, @Region, @PostalCode, @Country, @Phone, @Fax);
    END
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_UpdateCustomers
    @CompanyName NVARCHAR(40),
    @ContactName NVARCHAR(30) = NULL,
    @ContactTitle NVARCHAR(30) = NULL,
    @Address NVARCHAR(60) = NULL,
    @City NVARCHAR(15) = NULL,
    @Region NVARCHAR(15) = NULL,
    @PostalCode NVARCHAR(10) = NULL,
    @Country NVARCHAR(15) = NULL,
    @Phone NVARCHAR(24) = NULL,
    @Fax NVARCHAR(24) = NULL,
    @CustomerID NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Customers
    SET
        CompanyName = @CompanyName,
        ContactName = @ContactName,
        ContactTitle = @ContactTitle,
        Address = @Address,
        City = @City,
        Region = @Region,
        PostalCode = @PostalCode,
        Country = @Country,
        Phone = @Phone,
        Fax = @Fax
    WHERE CustomerID = @CustomerID
      AND IsDeleted = 0;

    SELECT @@ROWCOUNT;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_DeleteCustomers
    @CustomerID NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    -- Soft delete: the row stays in the table and is flagged (see db/migrations/001-add-soft-delete.sql).
    UPDATE dbo.Customers
    SET
        IsDeleted = 1,
        DeletedAt = SYSUTCDATETIME()
    WHERE CustomerID = @CustomerID
      AND IsDeleted = 0;

    SELECT @@ROWCOUNT;
END
GO
