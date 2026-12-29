// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
namespace DaemonJournal.Models;
public sealed class MarketQuote
{
public int Id { get; set; }
public string Symbol { get; set; } =
string.Empty;

public decimal? Bid { get; set; }
public decimal? Ask { get; set; }
public decimal LastPrice { get; set; }
public decimal ChangePercent { get; set; }
public decimal? PreviousPrice { get; set; }
public DateTime UpdatedAt { get; set; } =
DateTime.Now;
public bool IsPositive =>
ChangePercent >= 0;
public decimal Spread =>
Bid.HasValue && Ask.HasValue
? Ask.Value - Bid.Value
: 0;
}
