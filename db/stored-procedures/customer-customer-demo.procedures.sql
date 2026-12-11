-- =============================================================================
-- Customer / customer demographic link stored procedures
-- Table: dbo.CustomerCustomerDemo   Key: CustomerID + CustomerTypeID (composite)
-- Called by CustomerCustomerDemoRepository (api/NorthWind.Infrastructure/Repositories/CustomerCustomerDemoRepository.cs).
-- Procedure names use "CustomerCustomerDemos" (with an s) because the repository calls them that.
-- No service or controller uses this repository yet.
-- Safe to re-run (CREATE OR ALTER). Run against NorthWindDb.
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
      AND CustomerTypeID = @CustomerTypeId;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetAllCustomerCustomerDemos
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CustomerID, RTRIM(CustomerTypeID) AS CustomerTypeID
    FROM dbo.CustomerCustomerDemo
    ORDER BY CustomerID, CustomerTypeID;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_AddCustomerCustomerDemos
    @CustomerId NCHAR(5),
    @CustomerTypeId NCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.CustomerCustomerDemo (CustomerID, CustomerTypeID)
    VALUES (@CustomerId, @CustomerTypeId);
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_DeleteCustomerCustomerDemos
    @CustomerId NVARCHAR(50),
    @CustomerTypeId NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.CustomerCustomerDemo
    WHERE CustomerID = @CustomerId
      AND CustomerTypeID = @CustomerTypeId;

    SELECT @@ROWCOUNT;
END
GO
