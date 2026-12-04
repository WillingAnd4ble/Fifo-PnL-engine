# Real-Time FIFO P&L Engine

A real-time P&L engine for a trading desk. It processes a stream of $m$ timestamped trades, each a pair $(p_j, q_j)$ where:

- $p_j$ is the execution price
- $q_j$ is the signed quantity ($q_j > 0$ for buys, $q_j < 0$ for sells)

The stream is processed in a **single pass** in $O(m)$ time and $O(1)$ extra space (beyond the inventory queue).

**Level:** Hard

## Outputs

1. **Realized P&L**: computed with FIFO (first-in, first-out) inventory matching. When a trade offsets an existing position, it is matched against the oldest inventory lot first.
2. **Ending inventory and average cost**: the remaining open position after all trades, with its weighted-average cost basis.
3. **Maximum drawdown of cumulative realized P&L**: the largest peak-to-trough decline in running realized P&L over the trade sequence.

## Edge Cases Handled

- **Partial fills**: a trade may only partially offset the oldest lot, leaving a residual.
- **Zero-quantity records**: trades with $q_j = 0$ are no-ops and are skipped.
- **Fees**: each trade may carry an optional fee that reduces realized P&L.
- **NaN prices or quantities**: invalid records are skipped with a warning.

## Constraints

- $1 \le m \le 10^6$
- Prices and quantities are floating-point numbers.
- Fees are non-negative floats (default `0`).

## Example

**Input trades:**

```
[(100, +10), (102, +5), (105, -8), (103, -4), (101, +3)]
```

**FIFO matching:**

- **Sell 8 @ 105**: matched against lot 1 (bought 10 @ 100).
  Realized P&L = $8 \times (105 - 100) = +40$. Remaining in lot 1: 2 units @ 100.
- **Sell 4 @ 103**: matched against the remaining 2 from lot 1 @ 100, then 2 from lot 2 @ 102.
  Realized P&L = $2 \times (103 - 100) + 2 \times (103 - 102) = 6 + 2 = +8$.

**Results:**

| Metric | Value |
|---|---|
| Final realized P&L | **+48** |
| Ending inventory | 6 long (3 @ 102 from lot 2 + 3 @ 101 from the new buy) |
| Average cost | $(3 \times 102 + 3 \times 101) / 6 = 101.5$ |
| Cumulative realized P&L series | `[0, 0, +40, +48, +48]` |
| Max drawdown | **0** (peak = 48, no decline) |

## Complexity

**Why is it $O(m)$ when there's a loop inside a loop?** Each trade creates at most one lot, so at most $m$ lots are ever added to the queue. Each lot is removed at most once. Every pass of the inner matching loop either removes a lot or finishes the trade, so across the whole stream the inner loop runs at most $2m$ times in total, not $m$ times per trade. The total work is $O(m)$.

## Beyond the Problem Statement

- **Short positions and flips**: a sell with no long inventory opens a short lot, and buys then close shorts with the same FIFO rule. If a trade is larger than the whole open position, the leftover opens a new lot on the opposite side (for example, long 5 and sell 7 leaves you short 2).
- **Fee timing (design decision)**: the problem doesn't say when fees apply. Here each trade's fee is subtracted from realized P&L when that trade executes, for both opening and closing trades, so fees also show up in the drawdown series.
- **Floating-point tolerance**: quantities are compared with a small epsilon ($10^{-9}$) instead of exact equality. This stops tiny rounding leftovers from creating phantom "dust" lots.

## How to Run

```bash
dotnet run --project src/FifoPnl   # runs the example and prints the results
dotnet test                        # runs the unit tests
```
