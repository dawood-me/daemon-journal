// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
namespace DaemonJournal.Services;
public sealed class TradingCalculatorService
{
public sealed record CalculationResult(
decimal Balance,
decimal RiskPercent,
decimal RiskAmount,
decimal StopDistance,
decimal TargetDistance,
decimal LotSize,
decimal PotentialProfit,
decimal PotentialLoss,
decimal RiskReward,
decimal PipsAtStop,
decimal PipsAtTarget);
public CalculationResult Calculate(
decimal balance,
decimal riskPercent,
decimal entryPrice,
decimal stopLoss,
decimal takeProfit,
decimal pipSize,
decimal pipValuePerLot)
{
if (balance <= 0)
throw new
ArgumentOutOfRangeException(nameof(balance));
if (riskPercent <= 0 || riskPercent > 100)
throw new
ArgumentOutOfRangeException(nameof(riskPercent));
if (pipSize <= 0 || pipValuePerLot <= 0)
throw new
ArgumentOutOfRangeException(nameof(pipSize));
decimal stopDistance = Math.Abs(entryPrice decimal targetDistance = Math.Abs(takeProfit
entryPrice);
if (stopDistance == 0 || targetDistance == 0
throw new ArgumentException("Entry, stop
take-profit must be different.");
decimal riskAmount = balance * riskPercent /
decimal stopPips = stopDistance / pipSize;
decimal targetPips = targetDistance / pipSiz
decimal lotSize = riskAmount / (stopPips *
pipValuePerLot);
decimal potentialProfit = targetPips * pipVa

lotSize;
decimal potentialLoss = stopPips * pipValueP
lotSize;
return new CalculationResult(
balance,
riskPercent,
riskAmount,
stopDistance,
targetDistance,
lotSize,
potentialProfit,
potentialLoss,
targetDistance / stopDistance,
stopPips,
targetPips);
}
public decimal CalculateGoldProfit(
decimal entryPrice,
decimal exitPrice,
decimal lots,
decimal contractSize = 100m)
{
if (lots <= 0 || contractSize <= 0)
throw new ArgumentOutOfRangeException(na
return (exitPrice - entryPrice) * lots * con
}
public decimal CalculateGoldLoss(
decimal entryPrice,
decimal stopLoss,
decimal lots,
decimal contractSize = 100m)
{
return Math.Abs(entryPrice - stopLoss) * lot
contractSize;
}
public decimal CalculateRiskAmount(decimal balan
riskPercent)
{
if (balance < 0 || riskPercent < 0)
throw new
ArgumentOutOfRangeException(nameof(balance));
return balance * riskPercent / 100m;
}
public decimal CalculateRiskReward(
decimal entryPrice,
decimal stopLoss,

decimal takeProfit)
{
decimal risk = Math.Abs(entryPrice - stopLos
if (risk == 0)
return 0;
return Math.Abs(takeProfit - entryPrice) / r
}
}
