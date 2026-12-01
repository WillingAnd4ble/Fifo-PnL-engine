namespace FifoPnl;

/// <summary>A single execution. Quantity &gt; 0 = buy, &lt; 0 = sell. Fee is non-negative.</summary>
public readonly record struct Trade(double Price, double Quantity, double Fee = 0.0);

/// <summary>Result of processing a trade stream.</summary>
public sealed record PnlResult(
    double RealizedPnl,
    double EndingQuantity,
    double AverageCost,
    double MaxDrawdown,
    IReadOnlyList<string> Warnings);

public class Lot
{
    public double Price;
    public double Qty;
}

