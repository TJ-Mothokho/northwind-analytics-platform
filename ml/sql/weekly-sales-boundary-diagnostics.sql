/*
    Weekly sales boundary diagnostics
    ----------------------------------
    Uses the same active-row filters and Monday-start week calculation
    as WeeklySalesDataLoader.cs.

    Run against the Northwind database. This script is read-only.

    Important:
    An order's first/last observed date does not prove that a week is
    incomplete. These results identify the dataset's boundary weeks so
    their coverage can be checked before deciding whether to exclude them.
*/

SET NOCOUNT ON;

-- Result set 1: overall date range and active sales totals.
SELECT
    MIN(CAST(o.OrderDate AS DATE)) AS EarliestOrderDate,
    MAX(CAST(o.OrderDate AS DATE)) AS LatestOrderDate,
    COUNT(DISTINCT o.OrderID) AS TotalOrders,
    COUNT(*) AS TotalOrderLines,
    SUM(
        CAST(od.UnitPrice AS DECIMAL(18, 4))
        * od.Quantity
        * (1 - CAST(od.Discount AS DECIMAL(9, 4)))
    ) AS TotalRevenue
FROM dbo.Orders AS o
INNER JOIN dbo.[Order Details] AS od
    ON o.OrderID = od.OrderID
WHERE o.OrderDate IS NOT NULL
  AND o.IsDeleted = 0
  AND od.IsDeleted = 0;


-- Result set 2: first and last weekly buckets used by the ML data loader.
;WITH ActiveOrderLines AS
(
    SELECT
        o.OrderID,
        CAST(o.OrderDate AS DATE) AS OrderDate,
        CAST(od.UnitPrice AS DECIMAL(18, 4))
            * od.Quantity
            * (1 - CAST(od.Discount AS DECIMAL(9, 4))) AS LineRevenue
    FROM dbo.Orders AS o
    INNER JOIN dbo.[Order Details] AS od
        ON o.OrderID = od.OrderID
    WHERE o.OrderDate IS NOT NULL
      AND o.IsDeleted = 0
      AND od.IsDeleted = 0
),
WeeklySales AS
(
    SELECT
        DATEADD(
            DAY,
            (DATEDIFF(DAY, '19000101', OrderDate) / 7) * 7,
            '19000101'
        ) AS WeekStartDate,
        MIN(OrderDate) AS FirstObservedOrderDate,
        MAX(OrderDate) AS LastObservedOrderDate,
        COUNT(DISTINCT OrderID) AS TotalOrders,
        COUNT(*) AS TotalOrderLines,
        SUM(LineRevenue) AS WeeklyRevenue
    FROM ActiveOrderLines
    GROUP BY
        DATEADD(
            DAY,
            (DATEDIFF(DAY, '19000101', OrderDate) / 7) * 7,
            '19000101'
        )
),
MarkedWeeks AS
(
    SELECT
        *,
        MIN(WeekStartDate) OVER () AS FirstWeekStartDate,
        MAX(WeekStartDate) OVER () AS LastWeekStartDate
    FROM WeeklySales
)
SELECT
    CASE
        WHEN WeekStartDate = FirstWeekStartDate THEN 'First week'
        WHEN WeekStartDate = LastWeekStartDate THEN 'Last week'
    END AS Boundary,
    WeekStartDate,
    DATEADD(DAY, 6, WeekStartDate) AS WeekEndDate,
    FirstObservedOrderDate,
    LastObservedOrderDate,
    TotalOrders,
    TotalOrderLines,
    WeeklyRevenue
FROM MarkedWeeks
WHERE WeekStartDate = FirstWeekStartDate
   OR WeekStartDate = LastWeekStartDate
ORDER BY WeekStartDate;
