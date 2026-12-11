-- =============================================================================
-- Suppliers stored procedures
-- Table: dbo.Suppliers   Key: SupplierID (int, IDENTITY)
-- Generic procedures are called by Repository<TEntity, TId> (api/NorthWind.Infrastructure/Repository.cs).
-- HomePage is ntext in classic Northwind; the parameter uses nvarchar(max).
-- Safe to re-run (CREATE OR ALTER). Run against NorthWindDb.
-- =============================================================================

CREATE OR ALTER PROCEDURE dbo.SP_GetSuppliersById
    @SupplierID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        SupplierID AS Id,
        CompanyName,
        ContactName,
        ContactTitle,
        Address,
        City,
        Region,
        PostalCode,
        Country,
        Phone,
        Fax,
        HomePage
    FROM dbo.Suppliers
    WHERE SupplierID = @SupplierID;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetAllSuppliers
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        SupplierID AS Id,
        CompanyName,
        ContactName,
        ContactTitle,
        Address,
        City,
        Region,
        PostalCode,
        Country,
        Phone,
        Fax,
        HomePage
    FROM dbo.Suppliers
    ORDER BY SupplierID;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_AddSuppliers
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
    @HomePage NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Suppliers (CompanyName, ContactName, ContactTitle, Address, City, Region, PostalCode, Country, Phone, Fax, HomePage)
    VALUES (@CompanyName, @ContactName, @ContactTitle, @Address, @City, @Region, @PostalCode, @Country, @Phone, @Fax, @HomePage);

    SELECT CAST(SCOPE_IDENTITY() AS INT);
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_UpdateSuppliers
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
    @HomePage NVARCHAR(MAX) = NULL,
    @SupplierID INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Suppliers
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
        HomePage = @HomePage
    WHERE SupplierID = @SupplierID;

    SELECT @@ROWCOUNT;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_DeleteSuppliers
    @SupplierID INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Suppliers
    WHERE SupplierID = @SupplierID;

    SELECT @@ROWCOUNT;
END
GO
