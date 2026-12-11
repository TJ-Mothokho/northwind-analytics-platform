-- =============================================================================
-- Employee territories stored procedures
-- Table: dbo.EmployeeTerritories   Key: EmployeeID + TerritoryID (composite)
-- Called by EmployeeTerritoryRepository (api/NorthWind.Infrastructure/Repositories/EmployeeTerritoryRepository.cs).
-- Safe to re-run (CREATE OR ALTER). Run against NorthWindDb.
-- =============================================================================

CREATE OR ALTER PROCEDURE dbo.SP_GetEmployeeTerritoriesById
    @EmployeeId INT,
    @TerritoryId NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT EmployeeID, TerritoryID
    FROM dbo.EmployeeTerritories
    WHERE EmployeeID = @EmployeeId
      AND TerritoryID = @TerritoryId;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetAllEmployeeTerritories
AS
BEGIN
    SET NOCOUNT ON;

    SELECT EmployeeID, TerritoryID
    FROM dbo.EmployeeTerritories
    ORDER BY EmployeeID, TerritoryID;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetEmployeeTerritoriesByEmployeeId
    @EmployeeId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT EmployeeID, TerritoryID
    FROM dbo.EmployeeTerritories
    WHERE EmployeeID = @EmployeeId
    ORDER BY TerritoryID;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetEmployeeTerritoriesByTerritoryId
    @TerritoryId NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT EmployeeID, TerritoryID
    FROM dbo.EmployeeTerritories
    WHERE TerritoryID = @TerritoryId
    ORDER BY EmployeeID;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_AddEmployeeTerritories
    @EmployeeId INT,
    @TerritoryId NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.EmployeeTerritories (EmployeeID, TerritoryID)
    VALUES (@EmployeeId, @TerritoryId);
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_DeleteEmployeeTerritories
    @EmployeeId INT,
    @TerritoryId NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.EmployeeTerritories
    WHERE EmployeeID = @EmployeeId
      AND TerritoryID = @TerritoryId;

    SELECT @@ROWCOUNT;
END
GO
