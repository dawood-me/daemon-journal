// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
namespace DaemonJournal.Models;
public sealed class TradingSession
{
public string Name { get; set; } =
string.Empty;
public TimeSpan StartTime { get; set; }
public TimeSpan EndTime { get; set; }
public string TimeZoneId { get; set; } =
"UTC";
public bool IsActive { get; set; }
public TimeSpan RemainingTime { get; set; }
public string DisplayStatus =>
IsActive
? "Live"
: "Closed";
}
