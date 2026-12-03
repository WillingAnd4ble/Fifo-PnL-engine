namespace FifoPnl;
using System.Collections;
using System;
using System.ComponentModel.DataAnnotations;
using System.Net.Quic;

public class PnlEngine
{
    /// <summary>
    /// Single pass, O(m) time, O(1) extra space beyond the inventory queue.
    /// Returns FIFO realized P&L, ending inventory + average cost, and max drawdown
    /// of cumulative realized P&L.
    /// </summary>
    /// 
    
    
    public static PnlResult Process(IEnumerable<Trade> trades)
    {
      

        Queue<Lot> queuelots = new();
        // TODO: your implementation
        double realizedPnl = 0;
        double endingQuantity = 0;
        double averageCost = 0;
        double averageCostNumerator = 0;
        double maxDrawdown = 0;
       
        const double Eps = 1e-9;
        var warnings = new List<string>();

        foreach (var trade in trades)
        {
            // Same side add to queue I think this block is ready. 
            if (queuelots.Count() == 0 || (endingQuantity * trade.Quantity) >= 0)
            {
                queuelots.Enqueue(new Lot {Price = trade.Price, Qty = trade.Quantity });
                endingQuantity += trade.Quantity;
            }  
            else
            {
                
                double remaining = trade.Quantity;

                while(Math.Abs(remaining) > Eps && queuelots.Count > 0)
                {
                    var front = queuelots.Peek();
                    double matched = Math.Min(Math.Abs(front.Qty), Math.Abs(remaining));
                    double signedMatched = Math.Sign(trade.Quantity) * matched;
                   
                    realizedPnl += (front.Price - trade.Price) * signedMatched;
                    front.Qty += signedMatched;
                    remaining -= signedMatched;
                    endingQuantity += signedMatched;
                    
                    if (Math.Abs(front.Qty) < Eps) 
                        queuelots.Dequeue();
                    
                }

            }

        }
        foreach (var lot in queuelots)
        {
            averageCostNumerator += lot.Qty * lot.Price; 
        } 
        if (Math.Abs(endingQuantity) > Eps) averageCost = averageCostNumerator / endingQuantity; 

    return new PnlResult(realizedPnl, endingQuantity, averageCost, maxDrawdown, warnings);
    }

}
