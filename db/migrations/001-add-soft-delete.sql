-- =============================================================================
-- 001 - Add soft-delete columns
--
-- Adds IsDeleted (BIT, default 0) and DeletedAt (DATETIME2(0), UTC) to the 13 tables the API
-- writes to. The Delete stored procedures set them instead of removing rows, and every read
-- procedure filters on IsDeleted = 0.
--
-- Run this BEFORE the scripts in db/stored-procedures (they reference the new columns).
-- Safe to re-run: a table that already has the column is skipped.
-- Existing rows get IsDeleted = 0, so nothing disappears when this is applied.
--
-- Not covered: the Northwind sample views and procedures (Invoices, "Sales by Year", CustOrderHist,
-- and so on) do not filter on IsDeleted. The API does not use them.
-- =============================================================================

IF COL_LENGTH(N'dbo.Categories', N'IsDeleted') IS NULL
BEGIN
    ALTER TABLE dbo.Categories ADD
        IsDeleted BIT NOT NULL CONSTRAINT DF_Categories_IsDeleted DEFAULT (0),
        DeletedAt DATETIME2(0) NULL;
END
GO

IF COL_LENGTH(N'dbo.Customers', N'IsDeleted') IS NULL
BEGIN
    ALTER TABLE dbo.Customers ADD
        IsDeleted BIT NOT NULL CONSTRAINT DF_Customers_IsDeleted DEFAULT (0),
        DeletedAt DATETIME2(0) NULL;
END
GO

IF COL_LENGTH(N'dbo.Employees', N'IsDeleted') IS NULL
BEGIN
    ALTER TABLE dbo.Employees ADD
        IsDeleted BIT NOT NULL CONSTRAINT DF_Employees_IsDeleted DEFAULT (0),
        DeletedAt DATETIME2(0) NULL;
END
GO

IF COL_LENGTH(N'dbo.Orders', N'IsDeleted') IS NULL
BEGIN
    ALTER TABLE dbo.Orders ADD
        IsDeleted BIT NOT NULL CONSTRAINT DF_Orders_IsDeleted DEFAULT (0),
        DeletedAt DATETIME2(0) NULL;
END
GO

IF COL_LENGTH(N'dbo.[Order Details]', N'IsDeleted') IS NULL
BEGIN
    ALTER TABLE dbo.[Order Details] ADD
        IsDeleted BIT NOT NULL CONSTRAINT DF_Order_Details_IsDeleted DEFAULT (0),
        DeletedAt DATETIME2(0) NULL;
END
GO

IF COL_LENGTH(N'dbo.Products', N'IsDeleted') IS NULL
BEGIN
    ALTER TABLE dbo.Products ADD
        IsDeleted BIT NOT NULL CONSTRAINT DF_Products_IsDeleted DEFAULT (0),
        DeletedAt DATETIME2(0) NULL;
END
GO

IF COL_LENGTH(N'dbo.Suppliers', N'IsDeleted') IS NULL
BEGIN
    ALTER TABLE dbo.Suppliers ADD
        IsDeleted BIT NOT NULL CONSTRAINT DF_Suppliers_IsDeleted DEFAULT (0),
        DeletedAt DATETIME2(0) NULL;
END
GO

IF COL_LENGTH(N'dbo.Shippers', N'IsDeleted') IS NULL
BEGIN
    ALTER TABLE dbo.Shippers ADD
        IsDeleted BIT NOT NULL CONSTRAINT DF_Shippers_IsDeleted DEFAULT (0),
        DeletedAt DATETIME2(0) NULL;
END
GO

IF COL_LENGTH(N'dbo.Region', N'IsDeleted') IS NULL
BEGIN
    ALTER TABLE dbo.Region ADD
        IsDeleted BIT NOT NULL CONSTRAINT DF_Region_IsDeleted DEFAULT (0),
        DeletedAt DATETIME2(0) NULL;
END
GO

IF COL_LENGTH(N'dbo.Territories', N'IsDeleted') IS NULL
BEGIN
    ALTER TABLE dbo.Territories ADD
        IsDeleted BIT NOT NULL CONSTRAINT DF_Territories_IsDeleted DEFAULT (0),
        DeletedAt DATETIME2(0) NULL;
END
GO

IF COL_LENGTH(N'dbo.EmployeeTerritories', N'IsDeleted') IS NULL
BEGIN
    ALTER TABLE dbo.EmployeeTerritories ADD
        IsDeleted BIT NOT NULL CONSTRAINT DF_EmployeeTerritories_IsDeleted DEFAULT (0),
        DeletedAt DATETIME2(0) NULL;
END
GO

IF COL_LENGTH(N'dbo.CustomerDemographics', N'IsDeleted') IS NULL
BEGIN
    ALTER TABLE dbo.CustomerDemographics ADD
        IsDeleted BIT NOT NULL CONSTRAINT DF_CustomerDemographics_IsDeleted DEFAULT (0),
        DeletedAt DATETIME2(0) NULL;
END
GO

IF COL_LENGTH(N'dbo.CustomerCustomerDemo', N'IsDeleted') IS NULL
BEGIN
    ALTER TABLE dbo.CustomerCustomerDemo ADD
        IsDeleted BIT NOT NULL CONSTRAINT DF_CustomerCustomerDemo_IsDeleted DEFAULT (0),
        DeletedAt DATETIME2(0) NULL;
END
GO
