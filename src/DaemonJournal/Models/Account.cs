// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
namespace DaemonJournal.Models;
public sealed class Account
{
public int Id { get; set; }
public string Name { get; set; } = "Main Account
public string AccountType { get; set; } = "Live"
public string Broker { get; set; } = string.Empt
public string Currency { get; set; } = "USD";
public decimal InitialBalance { get; set; }
public decimal CurrentBalance { get; set; }
public bool IsActive { get; set; }
public DateTime CreatedAt { get; set; } = DateTi
public DateTime? UpdatedAt { get; set; }
public decimal ProfitLoss =>
CurrentBalance - InitialBalance;
public decimal ProfitLossPercent =>
InitialBalance == 0
? 0
: ProfitLoss / InitialBalance * 100;
}
