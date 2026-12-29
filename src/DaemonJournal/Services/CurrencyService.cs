// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
namespace DaemonJournal.Services;
public sealed class CurrencyService
{
public decimal UsdToPkr(decimal usd, decimal exc
{

ValidateRate(exchangeRate);
return Math.Round(usd * exchangeRate, 2);
}
public decimal PkrToUsd(decimal pkr, decimal exc
{
ValidateRate(exchangeRate);
return Math.Round(pkr / exchangeRate, 2);
}
public decimal Convert(
decimal amount,
string fromCurrency,
string toCurrency,
decimal usdToPkrRate)
{
ValidateRate(usdToPkrRate);
fromCurrency = fromCurrency.Trim().ToUpperIn
toCurrency = toCurrency.Trim().ToUpperInvari
if (fromCurrency == toCurrency)
return amount;
if (fromCurrency == "USD" && toCurrency == "
return UsdToPkr(amount, usdToPkrRate);
if (fromCurrency == "PKR" && toCurrency == "
return PkrToUsd(amount, usdToPkrRate);
throw new NotSupportedException(
$"Conversion from {fromCurrency} to {toC
not supported.");
}
private static void ValidateRate(decimal rate)
{
if (rate <= 0)
throw new ArgumentOutOfRangeException(
nameof(rate),
"Exchange rate must be greater than
}
}
