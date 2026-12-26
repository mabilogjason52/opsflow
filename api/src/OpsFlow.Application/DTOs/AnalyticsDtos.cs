namespace OpsFlow.Application.DTOs;

public record CategoryTreeDto(int Id, string Name, int Depth, string FullPath);

public record MonthlyRevenueDto(
    DateTime RevenueMonth,
    int OrderCount,
    decimal Revenue,
    decimal RunningTotal,
    decimal? PrevMonthRevenue,
    decimal? MoMGrowthPercent
);

public record ReportExportResult(string FileName, string ContentType, byte[] Content);
