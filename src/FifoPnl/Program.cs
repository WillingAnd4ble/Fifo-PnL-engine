using FifoPnl;

var trades = new[]
{
    new Trade(100, +10),
    new Trade(102, +5),
    new Trade(105, -8),
    new Trade(103, -4),
    new Trade(101, +3),
};

var r = PnlEngine.Process(trades);
Console.WriteLine($"Realized P&L : {r.RealizedPnl}");
Console.WriteLine($"Ending qty   : {r.EndingQuantity}");
Console.WriteLine($"Avg cost     : {r.AverageCost}");
Console.WriteLine($"Max drawdown : {r.MaxDrawdown}");
foreach (var w in r.Warnings) Console.WriteLine($"WARN: {w}");
