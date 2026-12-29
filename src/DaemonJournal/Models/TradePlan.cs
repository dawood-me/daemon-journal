// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
namespace DaemonJournal.Models;
public sealed class TradePlan
{
public string Symbol { get; set; } = "XAUUSD";
public string Direction { get; set; } = "Buy";
public decimal EntryPrice { get; set; }
public decimal StopLoss { get; set; }
public decimal TakeProfit { get; set; }
public decimal RiskPercent { get; set; } = 1m;
public decimal AccountBalance { get; set; }
public decimal LotSize { get; set; }
public decimal RiskAmount { get; set; }
public decimal RewardAmount { get; set; }
public decimal RiskRewardRatio { get; set; }

public decimal StopDistance { get; set; }
public decimal TargetDistance { get; set; }
public decimal ExpectedProfit { get; set; }
public string SetupGrade { get; set; } =
string.Empty;
public bool IsValid { get; set; }
public string ValidationMessage { get; set; } =
string.Empty;
}
