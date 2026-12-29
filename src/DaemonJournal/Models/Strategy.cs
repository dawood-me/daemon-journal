// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
namespace DaemonJournal.Models;
public sealed class Strategy
{
public int Id { get; set; }
public string Name { get; set; } = string.Empty;
public string Description { get; set; } =
string.Empty;
public string MarketType { get; set; } = "Forex"
public string Rules { get; set; } =
string.Empty;
public string Timeframe { get; set; } =
string.Empty;
public bool IsActive { get; set; } = true;
public DateTime CreatedAt { get; set; } = DateTi
public override string ToString()

{
return Name;
}
}
