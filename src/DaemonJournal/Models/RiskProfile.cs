// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
namespace DaemonJournal.Models;
public sealed class RiskProfile
{
public int Id { get; set; }
public int AccountId { get; set; }
public decimal RiskPerTrade { get; set; } = 1m;
public decimal DailyLossLimit { get; set; } = 5m
public decimal MaxDrawdown { get; set; } = 10m;
public decimal ProfitTarget { get; set; } = 10m;
public int MaxTradesPerDay { get; set; } = 5;
public int MaxOpenTrades { get; set; } = 3;
public string PropFirmName { get; set; } =
string.Empty;
public string ChallengePhase { get; set; } =
string.Empty;
}
