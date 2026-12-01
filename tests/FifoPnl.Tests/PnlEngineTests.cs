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

    // TODO: add your own tests for the edge cases:
    //  - partial fills
    //  - zero-quantity records (skipped)
    //  - fees reducing realized P&L
    //  - NaN price/quantity (skipped with warning)
    //  - a case with non-zero drawdown
}
