using OpsFlow.Application.DTOs;
using OpsFlow.Application.Interfaces;
using OpsFlow.Application.Patterns.Factory;
using OpsFlow.Application.Patterns.Strategy;

namespace OpsFlow.UnitTests;

public class PatternTests
{
    private readonly PricingContext _pricing = new(new IPricingStrategy[]
    {
        new StandardPricingStrategy(),
        new BulkOrderDiscountStrategy(),
        new SeasonalPromoPricingStrategy()
    });

    private readonly ReportExporterFactory _exporterFactory = new(new IReportExporter[]
    {
        new CsvReportExporter(),
        new JsonReportExporter()
    });

    [Theory]
    [InlineData("Standard", 1000, 5, 0)]
    [InlineData("Bulk10", 1000, 9, 0)]
    [InlineData("Bulk10", 1000, 10, 100)]
    [InlineData("Seasonal15", 1000, 1, 150)]
    [InlineData("UnknownFallback", 1000, 5, 0)]
    public void PricingStrategy_CalculatesExpectedDiscount(string name, decimal subtotal, int qty, decimal expected)
    {
        var (_, discount) = _pricing.Apply(name, subtotal, qty);
        Assert.Equal(expected, discount);
    }

    [Fact]
    public void ReportExporterFactory_ExportsCsvAndJson()
    {
        var sample = new List<MonthlyRevenueDto>
        {
            new(new DateTime(2026, 12, 1), 12, 1500m, 1500m, null, null)
        };

        var csv = _exporterFactory.GetExporter("csv").ExportMonthlyRevenue(sample);
        var json = _exporterFactory.GetExporter("json").ExportMonthlyRevenue(sample);

        Assert.Equal("text/csv", csv.ContentType);
        Assert.Equal("application/json", json.ContentType);
        Assert.NotEmpty(csv.Content);
        Assert.NotEmpty(json.Content);
    }

    [Fact]
    public void ReportExporterFactory_ThrowsOnUnsupportedFormat()
    {
        Assert.Throws<ArgumentException>(() => _exporterFactory.GetExporter("xml"));
    }
}
