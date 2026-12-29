// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
namespace DaemonJournal.Models;
public sealed class Trade
{
public int Id { get; set; }
public int AccountId { get; set; }

public int? StrategyId { get; set; }
public string Symbol { get; set; } = "XAUUSD";
public string Direction { get; set; } = "Buy";
public string Status { get; set; } = "Planned";
public decimal EntryPrice { get; set; }
public decimal StopLoss { get; set; }
public decimal TakeProfit { get; set; }
public decimal? ExitPrice { get; set; }
public decimal LotSize { get; set; }
public decimal RiskPercent { get; set; } = 1m;
public decimal RiskAmount { get; set; }
public decimal RewardAmount { get; set; }
public decimal ProfitLoss { get; set; }
public decimal Pips { get; set; }
public decimal RMultiple { get; set; }
public decimal Commission { get; set; }
public decimal Swap { get; set; }
public string SetupGrade { get; set; } = string.
public string TradeSession { get; set; } = strin
public DateTime? EntryTime { get; set; }
public DateTime? ExitTime { get; set; }
public string Notes { get; set; } = string.Empty
public DateTime CreatedAt { get; set; } = DateTi
public DateTime? UpdatedAt { get; set; }
public decimal NetProfitLoss =>
ProfitLoss - Commission + Swap;
public bool IsProfitable =>

Status == "Closed" && NetProfitLoss > 0;
public bool IsLosing =>
Status == "Closed" && NetProfitLoss < 0;
}
