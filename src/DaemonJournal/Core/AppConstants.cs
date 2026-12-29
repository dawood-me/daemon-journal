// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
namespace DaemonJournal.Core;
public static class AppConstants
{
public const string ApplicationName = "Daemon Jo
public const string DatabaseFileName = "journal.
public const int DatabaseVersion = 1;
public const string DefaultCurrency = "USD";
public const decimal DefaultRiskPercent = 1.0m;
public const int DefaultMaxTradesPerDay = 5;

public const int DefaultMaxOpenTrades = 3;
public const string ApiBaseUrl =
"https://api.biquote.com/";
public static readonly string[] NavigationPages
{
"Dashboard",
"Trades",
"Analytics",
"Watchlist",
"Market",
"Trade Planner",
"Calculator",
"Strategies",
"Calendar",
"Accounts",
"Risk & Prop",
"Reports",
"Settings"
};
public static readonly string[] ICTChecklistItem
{
"HTF Bias",
"Liquidity Sweep",
"CHoCH",
"FVG",
"Killzone"
};
public static readonly string[] TradeGrades =
{
"A+",
"A",
"B",
"C",
"D"
};
public static readonly string[] TradingSessions
{
"Asian",
"London",
"New York",
"London / New York Overlap"
};
}
