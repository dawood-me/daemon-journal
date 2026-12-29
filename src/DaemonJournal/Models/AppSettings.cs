// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
namespace DaemonJournal.Models;
public sealed class AppSettings
{
public string Currency { get; set; } = "USD";
public decimal UsdToPkrRate { get; set; } = 280m
public bool PinLockEnabled { get; set; }
public bool LaunchMinimized { get; set; }
public bool StartWithWindows { get; set; }
public bool ShowTicker { get; set; } = true;
public bool ShowSessionClock { get; set; } = tru
public bool NotificationsEnabled { get; set; } =
public string Theme { get; set; } = "Light";
public string DefaultAccountCurrency { get; set;
"USD";
public string DateFormat { get; set; } =
"dd MMM yyyy";
public string TimeFormat { get; set; } =
"HH:mm:ss";
}
