using System.Text;
using System.Text.Json;
using OpsFlow.Application.DTOs;
using OpsFlow.Application.Interfaces;

namespace OpsFlow.Application.Patterns.Factory;

public sealed class CsvReportExporter : IReportExporter
{
    public string Format => "csv";

    public ReportExportResult ExportMonthlyRevenue(IReadOnlyList<MonthlyRevenueDto> rows)
    {
        var sb = new StringBuilder();
        sb.AppendLine("RevenueMonth,OrderCount,Revenue,RunningTotal,PrevMonthRevenue,MoMGrowthPercent");
        foreach (var r in rows)
        {
            sb.AppendLine($"{r.RevenueMonth:yyyy-MM-dd},{r.OrderCount},{r.Revenue},{r.RunningTotal},{r.PrevMonthRevenue},{r.MoMGrowthPercent}");
        }

        return new ReportExportResult(
            $"opsflow-revenue-{DateTime.UtcNow:yyyyMMdd}.csv",
            "text/csv",
            Encoding.UTF8.GetBytes(sb.ToString()));
    }
}

public sealed class JsonReportExporter : IReportExporter
{
    public string Format => "json";

    public ReportExportResult ExportMonthlyRevenue(IReadOnlyList<MonthlyRevenueDto> rows)
    {
        var json = JsonSerializer.Serialize(rows, new JsonSerializerOptions { WriteIndented = true });
        return new ReportExportResult(
            $"opsflow-revenue-{DateTime.UtcNow:yyyyMMdd}.json",
            "application/json",
            Encoding.UTF8.GetBytes(json));
    }
}

public sealed class ReportExporterFactory : IReportExporterFactory
{
    private readonly IReadOnlyDictionary<string, IReportExporter> _exporters;

    public ReportExporterFactory(IEnumerable<IReportExporter> exporters)
    {
        _exporters = exporters.ToDictionary(e => e.Format, StringComparer.OrdinalIgnoreCase);
    }

    public IReportExporter GetExporter(string format)
    {
        if (_exporters.TryGetValue(format, out var exporter))
            return exporter;

        throw new ArgumentException($"Unsupported export format '{format}'. Supported formats: {string.Join(", ", _exporters.Keys)}");
    }
}
