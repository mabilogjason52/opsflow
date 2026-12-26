using OpsFlow.Application.DTOs;

namespace OpsFlow.Application.Interfaces;

public interface IAnalyticsRepository
{
    Task<IReadOnlyList<CategoryTreeDto>> GetCategoryTreeAsync(CancellationToken ct = default);
    Task<IReadOnlyList<MonthlyRevenueDto>> GetMonthlyRevenueAsync(CancellationToken ct = default);
}

public interface IPricingStrategy
{
    string Name { get; }
    decimal CalculateDiscount(decimal subtotal, int totalQuantity);
}

public interface IReportExporter
{
    string Format { get; }
    ReportExportResult ExportMonthlyRevenue(IReadOnlyList<MonthlyRevenueDto> rows);
}

public interface IReportExporterFactory
{
    IReportExporter GetExporter(string format);
}
