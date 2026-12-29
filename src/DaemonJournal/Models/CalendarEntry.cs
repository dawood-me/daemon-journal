// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
namespace DaemonJournal.Models;
public sealed class CalendarEntry
{
public DateTime Date { get; set; }
public int TradeCount { get; set; }
public decimal ProfitLoss { get; set; }
public decimal NetProfitLoss { get; set; }
public List<Trade> Trades { get; set; } = new();
public string ResultStatus =>
NetProfitLoss > 0
? "Profit"
: NetProfitLoss < 0
? "Loss"
: "BreakEven";
}
