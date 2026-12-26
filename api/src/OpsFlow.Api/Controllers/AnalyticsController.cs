using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpsFlow.Application.Interfaces;

namespace OpsFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AnalyticsController : ControllerBase
{
    private readonly IAnalyticsRepository _analytics;
    private readonly IReportExporterFactory _exporterFactory;

    public AnalyticsController(IAnalyticsRepository analytics, IReportExporterFactory exporterFactory)
    {
        _analytics = analytics;
        _exporterFactory = exporterFactory;
    }

    [HttpGet("categories/tree")]
    public async Task<IActionResult> GetCategoryTree(CancellationToken ct)
        => Ok(await _analytics.GetCategoryTreeAsync(ct));

    [Authorize(Roles = "Admin,Manager")]
    [HttpGet("revenue/monthly")]
    public async Task<IActionResult> GetMonthlyRevenue(CancellationToken ct)
        => Ok(await _analytics.GetMonthlyRevenueAsync(ct));

    [Authorize(Roles = "Admin,Manager")]
    [HttpGet("revenue/export")]
    public async Task<IActionResult> ExportMonthlyRevenue([FromQuery] string format = "csv", CancellationToken ct = default)
    {
        try
        {
            var rows = await _analytics.GetMonthlyRevenueAsync(ct);
            var exporter = _exporterFactory.GetExporter(format);
            var file = exporter.ExportMonthlyRevenue(rows);
            return File(file.Content, file.ContentType, file.FileName);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
