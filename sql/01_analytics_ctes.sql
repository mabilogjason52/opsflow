-- ============================================================
-- OpsFlow SQL Server Analytics: CTEs & Covering Indexes
-- ============================================================

-- 1. Covering indexes to eliminate table scans on reporting queries
CREATE INDEX IX_Orders_Status_OrderedAtUtc
    ON dbo.Orders (Status, OrderedAtUtc)
    INCLUDE (TotalAmount, DiscountAmount, UserId);

CREATE INDEX IX_OrderItems_OrderId_ProductId
    ON dbo.OrderItems (OrderId, ProductId)
    INCLUDE (Quantity, UnitPrice);

-- 2. Recursive CTE: Full category breadcrumb path & hierarchy depth
WITH CategoryTree AS (
    SELECT
        Id,
        Name,
        ParentCategoryId,
        0 AS Depth,
        CAST(Name AS NVARCHAR(400)) AS FullPath
    FROM dbo.Categories
    WHERE ParentCategoryId IS NULL

    UNION ALL

    SELECT
        c.Id,
        c.Name,
        c.ParentCategoryId,
        ct.Depth + 1,
        CAST(ct.FullPath + N' > ' + c.Name AS NVARCHAR(400))
    FROM dbo.Categories c
    INNER JOIN CategoryTree ct ON c.ParentCategoryId = ct.Id
)
SELECT Id, Name, Depth, FullPath
FROM CategoryTree
ORDER BY FullPath
OPTION (MAXRECURSION 10);

-- 3. Monthly Revenue CTE with Running Total & Month-over-Month Growth
WITH MonthlyRevenue AS (
    SELECT
        DATEFROMPARTS(YEAR(OrderedAtUtc), MONTH(OrderedAtUtc), 1) AS RevenueMonth,
        COUNT(*) AS OrderCount,
        SUM(TotalAmount) AS Revenue
    FROM dbo.Orders
    WHERE Status IN (1, 2) -- Paid or Shipped
    GROUP BY DATEFROMPARTS(YEAR(OrderedAtUtc), MONTH(OrderedAtUtc), 1)
)
SELECT
    RevenueMonth,
    OrderCount,
    Revenue,
    SUM(Revenue) OVER (ORDER BY RevenueMonth) AS RunningTotal,
    LAG(Revenue) OVER (ORDER BY RevenueMonth) AS PrevMonthRevenue,
    CAST(
        CASE
            WHEN LAG(Revenue) OVER (ORDER BY RevenueMonth) IS NULL OR LAG(Revenue) OVER (ORDER BY RevenueMonth) = 0
                THEN NULL
            ELSE ((Revenue - LAG(Revenue) OVER (ORDER BY RevenueMonth)) / LAG(Revenue) OVER (ORDER BY RevenueMonth)) * 100
        END
        AS DECIMAL(10, 2)
    ) AS MoMGrowthPercent
FROM MonthlyRevenue
ORDER BY RevenueMonth;
