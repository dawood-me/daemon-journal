// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
using DaemonJournal.Models;
namespace DaemonJournal.Core;
public static class AppState
{
public static string Currency { get; set; } = "U
public static decimal UsdToPkrRate { get; set; }
public static Account? ActiveAccount { get; set;
public static bool IsLocked { get; set; }
public static bool IsInitialized { get; private
public static DateTime ApplicationStartedAt { ge
set; }
public static string CurrentPage { get; set; } =
public static event Action? StateChanged;
public static void Initialize()
{
ApplicationStartedAt = DateTime.Now;
Currency = AppConstants.DefaultCurrency;
IsInitialized = true;
StateChanged?.Invoke();
}

public static void SetActiveAccount(Account acco
{
ActiveAccount = account;
StateChanged?.Invoke();
}
public static void SetCurrency(string currency)
{
if (currency != "USD" && currency != "PKR")
{
throw new ArgumentException(
"Currency must be USD or PKR.");
}
Currency = currency;
StateChanged?.Invoke();
}
public static decimal ConvertCurrency(decimal am
{
return Currency == "PKR"
? amount * UsdToPkrRate
: amount;
}
public static void SetExchangeRate(decimal rate)
{
if (rate <= 0)
{
throw new ArgumentOutOfRangeException(
nameof(rate));
}
UsdToPkrRate = rate;
StateChanged?.Invoke();
}
}
