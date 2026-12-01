namespace FifoPnl;
using System.Collections;
using System;
public class PnlEngine
{
    /// <summary>
    /// Single pass, O(m) time, O(1) extra space beyond the inventory queue.
    /// Returns FIFO realized P&amp;L, ending inventory + average cost, and max drawdown
    /// of cumulative realized P&amp;L.
    /// </summary>
    /// 
    
    
    public static PnlResult Process(IEnumerable<Trade> trades)
    {
      

        Queue<Lot> queuelots = new();
        // TODO: your implementation
        double realizedPnl = 0;
        double endingQuantity = 0;
        double averageCost = 0;
        double maxDrawdown = 0;
        IReadOnlyList<string> Warnings;

        foreach (var trade in trades)
        {
            // Same side add to queue I think this block is ready. 
            if (queuelots.Count() == 0 || (endingQuantity * trade.Quantity) >= 0)
            {
                queuelots.Enqueue(new Lot {Price = trade.Price, Qty = trade.Quantity });
                endingQuantity += trade.Quantity;
            }  
            else if (queuelots.Count() >= 1)
            {
                if ((endingQuantity * trade.Quantity) < 0)
                {
                    if (Math.Abs(queuelots.Peek().Qty) == Math.Abs(trade.Quantity))
                    {
                        realizedPnl += (queuelots.Peek().Price - trade.Price) * trade.Quantity;
                        endingQuantity = Math.Abs(endingQuantity) - Math.Abs(trade.Quantity);
                        queuelots.Dequeue();
                    }
                    else if (Math.Abs(queuelots.Peek().Qty) - Math.Abs(trade.Quantity) > 0)
                    {
                        realizedPnl += (queuelots.Peek().Price - trade.Price) * trade.Quantity;
                        double remaining = Math.Abs(queuelots.Peek().Qty) - Math.Abs(trade.Quantity);
                        queuelots.Peek().Qty -= trade.Quantity;

                    }
                    else if (queuelots.Peek().Qty - trade.Quantity < 0)
                    {
                        realizedPnl += (queuelots.Peek().Price - trade.Price) * trade.Quantity;
                        queuelots.Enqueue(new Lot {Price = trade.Price, Qty = trade.Quantity + queuelots.Peek().Qty});
                        queuelots.Dequeue();
                        
                    }
                }

            }
            else throw new Exception();

        }
    return new PnlResult(realizedPnl, endingQuantity, averageCost, maxDrawdown, Warnings);
    }

}
