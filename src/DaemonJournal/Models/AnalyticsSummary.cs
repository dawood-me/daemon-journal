// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
namespace DaemonJournal.Models;
public sealed class AnalyticsSummary
{
public int TotalTrades { get; set; }
public int WinningTrades { get; set; }
public int LosingTrades { get; set; }
public int BreakEvenTrades { get; set; }
public decimal NetProfitLoss { get; set; }
public decimal WinRate { get; set; }
public decimal ProfitFactor { get; set; }
public decimal AverageR { get; set; }
public decimal Expectancy { get; set; }
public decimal MaximumDrawdown { get; set; }

public decimal GrossProfit { get; set; }
public decimal GrossLoss { get; set; }
public decimal AverageWin { get; set; }
public decimal AverageLoss { get; set; }
public decimal LargestWin { get; set; }
public decimal LargestLoss { get; set; }
public decimal AverageTrade { get; set; }
public decimal RecoveryFactor { get; set; }
public decimal RiskRewardRatio { get; set; }
}
