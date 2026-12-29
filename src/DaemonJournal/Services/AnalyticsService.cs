// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
namespace DaemonJournal.Services;
public sealed class AnalyticsService
{
public sealed record TradeResult(
decimal NetProfit,
decimal RiskAmount,
DateTime ClosedAt);
public sealed record AnalyticsResult(
int TotalTrades,
int WinningTrades,
int LosingTrades,
decimal WinRate,
decimal GrossProfit,
decimal GrossLoss,
decimal NetProfit,
decimal ProfitFactor,
decimal Expectancy,
decimal AverageR,
decimal MaximumDrawdown,
decimal MaximumDrawdownPercent,
decimal AverageWin,
decimal AverageLoss);
public AnalyticsResult Calculate(
IEnumerable<TradeResult> trades,
decimal startingBalance)
{
if (startingBalance < 0)
throw new

ArgumentOutOfRangeException(nameof(startingBalance))
var list = trades.OrderBy(t => t.ClosedAt).T
int total = list.Count;
var winners = list.Where(t => t.NetProfit >
var losers = list.Where(t => t.NetProfit < 0
decimal grossProfit = winners.Sum(t => t.Net
decimal grossLoss = Math.Abs(losers.Sum(t =>
t.NetProfit));
decimal netProfit = list.Sum(t => t.NetProfi
decimal winRate = total == 0
? 0
: (decimal)winners.Count / total * 100m;
decimal profitFactor = grossLoss == 0
? (grossProfit > 0 ? decimal.MaxValue :
: grossProfit / grossLoss;
decimal expectancy = total == 0
? 0
: netProfit / total;
var rValues = list
.Where(t => t.RiskAmount > 0)
.Select(t => t.NetProfit / t.RiskAmount)
.ToList();
decimal averageR = rValues.Count == 0
? 0
: rValues.Average();
decimal averageWin = winners.Count == 0
? 0
: grossProfit / winners.Count;
decimal averageLoss = losers.Count == 0
? 0
: grossLoss / losers.Count;
decimal equity = startingBalance;
decimal peak = startingBalance;
decimal maximumDrawdown = 0;
decimal maximumDrawdownPercent = 0;
foreach (var trade in list)
{
equity += trade.NetProfit;
if (equity > peak)
peak = equity;

decimal drawdown = peak - equity;
decimal drawdownPercent = peak > 0
? drawdown / peak * 100m
: 0;
maximumDrawdown = Math.Max(maximumDrawdow
maximumDrawdownPercent =
Math.Max(maximumDrawdownPercent, draw
}
return new AnalyticsResult(
total,
winners.Count,
losers.Count,
winRate,
grossProfit,
grossLoss,
netProfit,
profitFactor,
expectancy,
averageR,
maximumDrawdown,
maximumDrawdownPercent,
averageWin,
averageLoss);
}
}
