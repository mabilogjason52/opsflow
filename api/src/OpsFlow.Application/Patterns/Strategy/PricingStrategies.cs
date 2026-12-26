using OpsFlow.Application.Interfaces;

namespace OpsFlow.Application.Patterns.Strategy;

public sealed class StandardPricingStrategy : IPricingStrategy
{
    public string Name => "Standard";
    public decimal CalculateDiscount(decimal subtotal, int totalQuantity) => 0m;
}

public sealed class BulkOrderDiscountStrategy : IPricingStrategy
{
    public string Name => "Bulk10";
    public decimal CalculateDiscount(decimal subtotal, int totalQuantity)
        => totalQuantity >= 10 ? Math.Round(subtotal * 0.10m, 2) : 0m;
}

public sealed class SeasonalPromoPricingStrategy : IPricingStrategy
{
    public string Name => "Seasonal15";
    public decimal CalculateDiscount(decimal subtotal, int totalQuantity)
        => Math.Round(subtotal * 0.15m, 2);
}

public sealed class PricingContext
{
    private readonly IReadOnlyDictionary<string, IPricingStrategy> _strategies;

    public PricingContext(IEnumerable<IPricingStrategy> strategies)
    {
        _strategies = strategies.ToDictionary(s => s.Name, StringComparer.OrdinalIgnoreCase);
    }

    public (string StrategyUsed, decimal DiscountAmount) Apply(string? strategyName, decimal subtotal, int totalQuantity)
    {
        var key = string.IsNullOrWhiteSpace(strategyName) ? "Standard" : strategyName;
        var strategy = _strategies.TryGetValue(key, out var found) ? found : _strategies["Standard"];
        return (strategy.Name, strategy.CalculateDiscount(subtotal, totalQuantity));
    }
}
