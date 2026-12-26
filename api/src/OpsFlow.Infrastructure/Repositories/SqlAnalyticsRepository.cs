using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using OpsFlow.Application.DTOs;
using OpsFlow.Application.Interfaces;

namespace OpsFlow.Infrastructure.Repositories;

public sealed class SqlAnalyticsRepository : IAnalyticsRepository
{
    private readonly string _connectionString;

    public SqlAnalyticsRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not configured.");
    }

    public async Task<IReadOnlyList<CategoryTreeDto>> GetCategoryTreeAsync(CancellationToken ct = default)
    {
        const string sql = """
            WITH CategoryTree AS (
                SELECT Id, Name, ParentCategoryId, 0 AS Depth, CAST(Name AS NVARCHAR(400)) AS FullPath
                FROM dbo.Categories
                WHERE ParentCategoryId IS NULL
                UNION ALL
                SELECT c.Id, c.Name, c.ParentCategoryId, ct.Depth + 1, CAST(ct.FullPath + N' > ' + c.Name AS NVARCHAR(400))
                FROM dbo.Categories c
                INNER JOIN CategoryTree ct ON c.ParentCategoryId = ct.Id
            )
            SELECT Id, Name, Depth, FullPath
            FROM CategoryTree
            ORDER BY FullPath
            OPTION (MAXRECURSION 10);
            """;

        await using var conn = new SqlConnection(_connectionString);
        var command = new CommandDefinition(sql, cancellationToken: ct);
        var rows = await conn.QueryAsync<CategoryTreeDto>(command);
        return rows.AsList();
    }

    public async Task<IReadOnlyList<MonthlyRevenueDto>> GetMonthlyRevenueAsync(CancellationToken ct = default)
    {
        const string sql = """
            WITH MonthlyRevenue AS (
                SELECT
                    DATEFROMPARTS(YEAR(OrderedAtUtc), MONTH(OrderedAtUtc), 1) AS RevenueMonth,
                    COUNT(*) AS OrderCount,
                    SUM(TotalAmount) AS Revenue
                FROM dbo.Orders
                WHERE Status IN (1, 2)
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
            """;

        await using var conn = new SqlConnection(_connectionString);
        var command = new CommandDefinition(sql, cancellationToken: ct);
        var rows = await conn.QueryAsync<MonthlyRevenueDto>(command);
        return rows.AsList();
    }
}
