using Microsoft.AspNetCore.Mvc;
using OpsFlow.Application.Patterns.Strategy;

namespace OpsFlow.Api.Controllers;

public record PricePreviewRequest(decimal Subtotal, int TotalQuantity, string? Strategy = "Standard");

[ApiController]
[Route("api/[controller]")]
public sealed class PricingController : ControllerBase
{
    private readonly PricingContext _pricing;

    public PricingController(PricingContext pricing) => _pricing = pricing;

    [HttpPost("preview")]
    public IActionResult Preview([FromBody] PricePreviewRequest request)
    {
        if (request.Subtotal < 0 || request.TotalQuantity < 0)
            return BadRequest(new { error = "Subtotal and TotalQuantity must be non-negative." });

        var (strategyUsed, discount) = _pricing.Apply(request.Strategy, request.Subtotal, request.TotalQuantity);
        return Ok(new
        {
            strategyUsed,
            subtotal = request.Subtotal,
            discountAmount = discount,
            totalAmount = request.Subtotal - discount
        });
    }
}
