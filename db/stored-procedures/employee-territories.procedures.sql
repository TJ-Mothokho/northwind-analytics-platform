-- =============================================================================
-- Employee territories stored procedures
-- Table: dbo.EmployeeTerritories   Key: EmployeeID + TerritoryID (composite)
-- Called by EmployeeTerritoryRepository (api/NorthWind.Infrastructure/Repositories/EmployeeTerritoryRepository.cs).
-- SP_AddEmployeeTerritories revives a soft-deleted assignment for the same employee and territory.
-- Soft delete: Delete procedures flag the row (IsDeleted/DeletedAt) and every read skips flagged rows.
-- Run db/migrations/001-add-soft-delete.sql first. Safe to re-run (CREATE OR ALTER). Run against NorthWindDb.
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
      AND TerritoryID = @TerritoryId
      AND IsDeleted = 0;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetAllEmployeeTerritories
AS
BEGIN
    SET NOCOUNT ON;

    SELECT EmployeeID, TerritoryID
    FROM dbo.EmployeeTerritories
    WHERE IsDeleted = 0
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
      AND IsDeleted = 0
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
      AND IsDeleted = 0
    ORDER BY EmployeeID;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_AddEmployeeTerritories
    @EmployeeId INT,
    @TerritoryId NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    -- If a soft-deleted row with this key exists, bring it back with the new values;
    -- otherwise insert a new row (a live duplicate still fails on the primary key).
    UPDATE dbo.EmployeeTerritories
    SET
        IsDeleted = 0,
        DeletedAt = NULL
    WHERE EmployeeID = @EmployeeId
      AND TerritoryID = @TerritoryId
      AND IsDeleted = 1;

    IF @@ROWCOUNT = 0
    BEGIN
        INSERT INTO dbo.EmployeeTerritories (EmployeeID, TerritoryID)
        VALUES (@EmployeeId, @TerritoryId);
    END
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_DeleteEmployeeTerritories
    @EmployeeId INT,
    @TerritoryId NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    -- Soft delete: the row stays in the table and is flagged (see db/migrations/001-add-soft-delete.sql).
    UPDATE dbo.EmployeeTerritories
    SET
        IsDeleted = 1,
        DeletedAt = SYSUTCDATETIME()
    WHERE EmployeeID = @EmployeeId
      AND TerritoryID = @TerritoryId
      AND IsDeleted = 0;

    SELECT @@ROWCOUNT;
END
GO
