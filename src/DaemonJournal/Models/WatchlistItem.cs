// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
namespace DaemonJournal.Models;
public sealed class WatchlistItem
{
public int Id { get; set; }
public string Symbol { get; set; } =
string.Empty;
public string DisplayName { get; set; } =
string.Empty;
public string AssetType { get; set; } =
"Forex";
public decimal? TargetPrice { get; set; }
public bool AlertEnabled { get; set; }
public string Notes { get; set; } =
string.Empty;
public decimal CurrentPrice { get; set; }
public decimal ChangePercent { get; set; }
public DateTime CreatedAt { get; set; } =
DateTime.Now;
}
