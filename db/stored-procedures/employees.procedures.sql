-- =============================================================================
-- Employees stored procedures
-- Table: dbo.Employees   Key: EmployeeID (int, IDENTITY)
-- Generic procedures are called by Repository<TEntity, TId> (api/NorthWind.Infrastructure/Repository.cs).
-- SP_GetEmployeesByManagerId is called by EmployeeRepository.GetSubordinatesAsync.
-- Photo is image and Notes is ntext in classic Northwind; parameters use (n)varchar(max).
-- Soft delete: Delete procedures flag the row (IsDeleted/DeletedAt) and every read skips flagged rows.
-- Run db/migrations/001-add-soft-delete.sql first. Safe to re-run (CREATE OR ALTER). Run against NorthWindDb.
-- =============================================================================

CREATE OR ALTER PROCEDURE dbo.SP_GetEmployeesById
    @EmployeeID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        EmployeeID AS Id,
        LastName,
        FirstName,
        Title,
        TitleOfCourtesy,
        BirthDate,
        HireDate,
        Address,
        City,
        Region,
        PostalCode,
        Country,
        HomePhone,
        Extension,
        Photo,
        Notes,
        ReportsTo,
        PhotoPath
    FROM dbo.Employees
    WHERE EmployeeID = @EmployeeID
      AND IsDeleted = 0;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetAllEmployees
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        EmployeeID AS Id,
        LastName,
        FirstName,
        Title,
        TitleOfCourtesy,
        BirthDate,
        HireDate,
        Address,
        City,
        Region,
        PostalCode,
        Country,
        HomePhone,
        Extension,
        Photo,
        Notes,
        ReportsTo,
        PhotoPath
    FROM dbo.Employees
    WHERE IsDeleted = 0
    ORDER BY EmployeeID;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_AddEmployees
    @LastName NVARCHAR(20),
    @FirstName NVARCHAR(10),
    @Title NVARCHAR(30) = NULL,
    @TitleOfCourtesy NVARCHAR(25) = NULL,
    @BirthDate DATETIME = NULL,
    @HireDate DATETIME = NULL,
    @Address NVARCHAR(60) = NULL,
    @City NVARCHAR(15) = NULL,
    @Region NVARCHAR(15) = NULL,
    @PostalCode NVARCHAR(10) = NULL,
    @Country NVARCHAR(15) = NULL,
    @HomePhone NVARCHAR(24) = NULL,
    @Extension NVARCHAR(4) = NULL,
    @Photo VARBINARY(MAX) = NULL,
    @Notes NVARCHAR(MAX) = NULL,
    @ReportsTo INT = NULL,
    @PhotoPath NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Employees (LastName, FirstName, Title, TitleOfCourtesy, BirthDate, HireDate, Address, City, Region, PostalCode, Country, HomePhone, Extension, Photo, Notes, ReportsTo, PhotoPath)
    VALUES (@LastName, @FirstName, @Title, @TitleOfCourtesy, @BirthDate, @HireDate, @Address, @City, @Region, @PostalCode, @Country, @HomePhone, @Extension, @Photo, @Notes, @ReportsTo, @PhotoPath);

    SELECT CAST(SCOPE_IDENTITY() AS INT);
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_UpdateEmployees
    @LastName NVARCHAR(20),
    @FirstName NVARCHAR(10),
    @Title NVARCHAR(30) = NULL,
    @TitleOfCourtesy NVARCHAR(25) = NULL,
    @BirthDate DATETIME = NULL,
    @HireDate DATETIME = NULL,
    @Address NVARCHAR(60) = NULL,
    @City NVARCHAR(15) = NULL,
    @Region NVARCHAR(15) = NULL,
    @PostalCode NVARCHAR(10) = NULL,
    @Country NVARCHAR(15) = NULL,
    @HomePhone NVARCHAR(24) = NULL,
    @Extension NVARCHAR(4) = NULL,
    @Photo VARBINARY(MAX) = NULL,
    @Notes NVARCHAR(MAX) = NULL,
    @ReportsTo INT = NULL,
    @PhotoPath NVARCHAR(255) = NULL,
    @EmployeeID INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Employees
    SET
        LastName = @LastName,
        FirstName = @FirstName,
        Title = @Title,
        TitleOfCourtesy = @TitleOfCourtesy,
        BirthDate = @BirthDate,
        HireDate = @HireDate,
        Address = @Address,
        City = @City,
        Region = @Region,
        PostalCode = @PostalCode,
        Country = @Country,
        HomePhone = @HomePhone,
        Extension = @Extension,
        Photo = @Photo,
        Notes = @Notes,
        ReportsTo = @ReportsTo,
        PhotoPath = @PhotoPath
    WHERE EmployeeID = @EmployeeID
      AND IsDeleted = 0;

    SELECT @@ROWCOUNT;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_DeleteEmployees
    @EmployeeID INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Soft delete: the row stays in the table and is flagged (see db/migrations/001-add-soft-delete.sql).
    UPDATE dbo.Employees
    SET
        IsDeleted = 1,
        DeletedAt = SYSUTCDATETIME()
    WHERE EmployeeID = @EmployeeID
      AND IsDeleted = 0;

    SELECT @@ROWCOUNT;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetEmployeesByManagerId
    @ManagerId INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Returns everyone who reports to @ManagerId, directly or indirectly (the manager is not included).
    -- The API adds the manager's own id itself (see OrderService.GetScopedEmployeeIdsAsync).
    -- The walk goes through soft-deleted employees too, so the reports of a deleted manager stay in the
    -- team; only deleted employees themselves are left out of the result.
    WITH Team AS
    (
        SELECT EmployeeID
        FROM dbo.Employees
        WHERE ReportsTo = @ManagerId

        UNION ALL

        SELECT child.EmployeeID
        FROM dbo.Employees AS child
        INNER JOIN Team AS parent ON child.ReportsTo = parent.EmployeeID
    )
    SELECT
        e.EmployeeID AS Id,
        e.LastName,
        e.FirstName,
        e.Title,
        e.TitleOfCourtesy,
        e.BirthDate,
        e.HireDate,
        e.Address,
        e.City,
        e.Region,
        e.PostalCode,
        e.Country,
        e.HomePhone,
        e.Extension,
        e.Photo,
        e.Notes,
        e.ReportsTo,
        e.PhotoPath
    FROM dbo.Employees AS e
    INNER JOIN Team AS t ON t.EmployeeID = e.EmployeeID
    WHERE e.EmployeeID <> @ManagerId
      AND e.IsDeleted = 0
    ORDER BY e.EmployeeID
    OPTION (MAXRECURSION 32);
END
GO
