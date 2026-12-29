// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
using Microsoft.Data.Sqlite;
using DaemonJournal.Services;
namespace DaemonJournal.Data;
public sealed class QuoteRepository
{
private readonly string _connectionString;
public QuoteRepository(string connectionString)
{
_connectionString = connectionString;
}
public async Task SaveQuotesAsync(
IEnumerable<MarketDataService.Quote> quotes)
{
await using var connection = new
SqliteConnection(_connectionString);
await connection.OpenAsync();
await using var transaction =

connection.BeginTransaction();
const string sql = """
INSERT INTO market_quotes
(symbol, bid, ask, timestamp)
VALUES
($symbol, $bid, $ask, $timestamp);
""";
foreach (var quote in quotes)
{
await using var command = new SqliteComm
sql,
connection,
transaction);
command.Parameters.AddWithValue("$symbol
quote.Symbol);
command.Parameters.AddWithValue("$bid",
command.Parameters.AddWithValue("$ask",
command.Parameters.AddWithValue(
"$timestamp",
quote.TimestampUtc.ToString("O"));
await command.ExecuteNonQueryAsync();
}
await transaction.CommitAsync();
}
public async Task<MarketDataService.Quote?> GetL
string symbol)
{
await using var connection = new
SqliteConnection(_connectionString);
await connection.OpenAsync();
const string sql = """
SELECT symbol, bid, ask, timestamp
FROM market_quotes
WHERE symbol = $symbol
ORDER BY timestamp DESC
LIMIT 1;
""";
await using var command = new SqliteCommand(
connection);
command.Parameters.AddWithValue("$symbol", s
await using var reader = await
command.ExecuteReaderAsync();
if (!await reader.ReadAsync())

return null;
return new MarketDataService.Quote(
reader.GetString(0),
reader.GetDecimal(1),
reader.GetDecimal(2),
DateTime.Parse(reader.GetString(3)).ToUniversalTime(
}
}
