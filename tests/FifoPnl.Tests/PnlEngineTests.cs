using FifoPnl;

namespace FifoPnl.Tests;

public class PnlEngineTests
{
    private const double Eps = 1e-9;

    [Fact]
    public void ProblemExample()
    {
        var trades = new[]
        {
            new Trade(100, +10),
            new Trade(102, +5),
            new Trade(105, -8),
            new Trade(103, -4),
            new Trade(101, +3),
        };

        var r = PnlEngine.Process(trades);

        Assert.Equal(48, r.RealizedPnl, Eps);
        Assert.Equal(6, r.EndingQuantity, Eps);
        Assert.Equal(101.5, r.AverageCost, Eps);
        Assert.Equal(0, r.MaxDrawdown, Eps);
    }

    [Fact]
    public void ZeroQuantitySkipped()
    {
        var trades = new[]
        {
            new Trade(100, 0, 0),
            new Trade(100, 0),
        };

        var r = PnlEngine.Process(trades);

        Assert.Equal(0, r.RealizedPnl, Eps);
        Assert.Equal(0, r.EndingQuantity, Eps);
        Assert.Equal(0, r.AverageCost, Eps);
        Assert.Equal(0, r.MaxDrawdown, Eps);
    }

    [Fact]
    public void FlipLongToShort()
    {
        var trades = new[]
        {
            new Trade(100, +5, 0),
            new Trade(110, -2, 0),
            new Trade(90, -5, 0),
        };

        var r = PnlEngine.Process(trades);

        Assert.Equal(-10, r.RealizedPnl, Eps);
        Assert.Equal(-2, r.EndingQuantity, Eps);
        Assert.Equal(90, r.AverageCost, Eps);
        Assert.Equal(30, r.MaxDrawdown, Eps);
    }

    [Fact]
    public void FeesReduceRealizedPnl()
    {
        // Buy 10 @ 100 (fee 1), sell 10 @ 105 (fee 1).
        // Gross = 10 × 5 = 50, minus fees 2 → 48.
        // Series: [-1, 48] → peak 0 before the dip to -1 → max drawdown 1.
        var trades = new[]
        {
            new Trade(100, +10, 1),
            new Trade(105, -10, 1),
        };

        var r = PnlEngine.Process(trades);

        Assert.Equal(48, r.RealizedPnl, Eps);
        Assert.Equal(0, r.EndingQuantity, Eps);
        Assert.Equal(0, r.AverageCost, Eps);
        Assert.Equal(1, r.MaxDrawdown, Eps);
    }

    [Fact]
    public void NaNRecordsSkippedWithWarning()
    {
        // The NaN price and the NaN quantity are skipped.
        // What's left: buy 10 @ 100, sell 4 @ 105 → P&L 4 × 5 = 20, long 6 @ 100.
        var trades = new[]
        {
            new Trade(100, +10),
            new Trade(double.NaN, +5),
            new Trade(105, double.NaN),
            new Trade(105, -4),
        };

        var r = PnlEngine.Process(trades);

        Assert.Equal(20, r.RealizedPnl, Eps);
        Assert.Equal(6, r.EndingQuantity, Eps);
        Assert.Equal(100, r.AverageCost, Eps);
        Assert.Equal(0, r.MaxDrawdown, Eps);
        Assert.Equal(2, r.Warnings.Count);
    }
}
