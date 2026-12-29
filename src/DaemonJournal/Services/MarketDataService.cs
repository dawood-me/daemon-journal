// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
[
{
"symbol": "XAUUSD",
"bid": 5012.40,
"ask": 5012.60,

"timestamp": "2026-12-30T12:00:00Z"
}
]

Code:
csharp

using System.Globalization;
using System.Net.Http;
using System.Text.Json;
namespace DaemonJournal.Services;
public sealed class MarketDataService : IDisposable
{
private readonly HttpClient _httpClient;
public MarketDataService(HttpClient? httpClient
{
_httpClient = httpClient ?? new HttpClient
{
Timeout = TimeSpan.FromSeconds(15)
};
}
public sealed record Quote(
string Symbol,
decimal Bid,
decimal Ask,
DateTime TimestampUtc)
{
public decimal Mid =>
Math.Round((Bid + Ask) / 2m, 5);
public decimal Spread => Ask - Bid;
}
public async Task<IReadOnlyList<Quote>> GetQuote
Uri endpoint,
CancellationToken cancellationToken = defaul
{
if (endpoint is null ||
!endpoint.IsAbsoluteUri ||
endpoint.Scheme != Uri.UriSchemeHttps)
{
throw new ArgumentException(
"A valid HTTPS API endpoint is requi
nameof(endpoint));
}
using var response = await _httpClient.GetAs

endpoint,
cancellationToken);
response.EnsureSuccessStatusCode();
await using var stream =
await
response.Content.ReadAsStreamAsync(cancellationToken
using var document = await JsonDocument.Pars
stream,
cancellationToken: cancellationToken);
if (document.RootElement.ValueKind != JsonVa
throw new InvalidDataException(
"The quote API response must be a JS
var quotes = new List<Quote>();
foreach (var item in
document.RootElement.EnumerateArray())
{
string symbol = ReadString(item, "symbol
decimal bid = ReadDecimal(item, "bid");
decimal ask = ReadDecimal(item, "ask");
DateTime timestamp = ReadDate(item, "tim
if (string.IsNullOrWhiteSpace(symbol) ||
ask <= 0 || ask < bid)
continue;
quotes.Add(new Quote(
symbol,
bid,
ask,
timestamp.ToUniversalTime()));
}
return quotes;
}
private static string ReadString(JsonElement ite
property)
{
return item.TryGetProperty(property, out var
? value.GetString() ?? string.Empty
: string.Empty;
}
private static decimal ReadDecimal(JsonElement i
property)
{
if (!item.TryGetProperty(property, out var v

throw new InvalidDataException($"Missing
{property}");
if (value.ValueKind == JsonValueKind.Number
value.TryGetDecimal(out decimal number))
return number;
if (value.ValueKind == JsonValueKind.String
decimal.TryParse(
value.GetString(),
NumberStyles.Any,
CultureInfo.InvariantCulture,
out number))
return number;
throw new InvalidDataException(
$"Invalid numeric quote field: {property
}
private static DateTime ReadDate(JsonElement ite
property)
{
if (!item.TryGetProperty(property, out var v
!DateTime.TryParse(
value.GetString(),
CultureInfo.InvariantCulture,
DateTimeStyles.AssumeUniversal |
DateTimeStyles.AdjustToUniversal,
out DateTime timestamp))
{
throw new InvalidDataException(
$"Invalid quote timestamp: {property
}
return timestamp;
}
public void Dispose()
{
_httpClient.Dispose();
}
}
