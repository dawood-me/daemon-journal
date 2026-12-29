// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
using DaemonJournal.Models;
namespace DaemonJournal.Data;
public sealed class AnalyticsRepository
{
private readonly TradeRepository _tradeRepositor
public async Task<List<Trade>> GetClosedTradesAs
int? accountId = null)
{
return await _tradeRepository.GetByStatusAsy
"Closed",
accountId);
}
public async Task<List<Trade>> GetClosedTradesAs
DateTime startDate,
DateTime endDate,
int? accountId = null)
{
var trades = await GetClosedTradesAsync(acco
return trades
.Where(t =>
t.ExitTime.HasValue &&
t.ExitTime.Value.Date >= startDate.D
t.ExitTime.Value.Date <= endDate.Dat
.OrderBy(t => t.ExitTime)
.ToList();
}
public async Task<List<decimal>> GetEquityHistor
int accountId)
{
var values = new List<decimal>();
await using var connection =
await DatabaseManager.GetConnectionAsync
await using var command = connection.CreateC
command.CommandText = """
SELECT equity
FROM equity_snapshots
WHERE account_id = $account
ORDER BY recorded_at ASC;
""";
command.Parameters.AddWithValue(
"$account", accountId);

await using var reader = await
command.ExecuteReaderAsync();
while (await reader.ReadAsync())
{
values.Add(Convert.ToDecimal(reader["equ
}
return values;
}
public async Task SaveEquitySnapshotAsync(
int accountId,
decimal balance,
decimal equity,
decimal floatingPnl = 0)
{
await using var connection =
await DatabaseManager.GetConnectionAsync
await using var command = connection.CreateC
command.CommandText = """
INSERT INTO equity_snapshots
(
account_id,
balance,
equity,
floating_pnl,
recorded_at
)
VALUES
(
$account,
$balance,
$equity,
$floating,
$recorded
);
""";
command.Parameters.AddWithValue("$account",
command.Parameters.AddWithValue("$balance",
command.Parameters.AddWithValue("$equity", e
command.Parameters.AddWithValue("$floating",
command.Parameters.AddWithValue(
"$recorded", DateTime.Now.ToString("O"))
await command.ExecuteNonQueryAsync();
}
public async Task<decimal> GetTotalProfitLossAsy

int? accountId = null)
{
await using var connection =
await DatabaseManager.GetConnectionAsync
await using var command = connection.CreateC
command.CommandText = accountId.HasValue
? """
SELECT COALESCE(
SUM(profit_loss - commission + swa
FROM trades
WHERE status = 'Closed'
AND account_id = $account;
"""
: """
SELECT COALESCE(
SUM(profit_loss - commission + swa
FROM trades
WHERE status = 'Closed';
""";
if (accountId.HasValue)
{
command.Parameters.AddWithValue(
"$account", accountId.Value);
}
object? result = await command.ExecuteScalar
return Convert.ToDecimal(result ?? 0);
}
public async Task<int> GetTradeCountAsync(
string status,
int? accountId = null)
{
await using var connection =
await DatabaseManager.GetConnectionAsync
await using var command = connection.CreateC
command.CommandText = accountId.HasValue
? """
SELECT COUNT(*)
FROM trades
WHERE status = $status
AND account_id = $account;
"""
: """
SELECT COUNT(*)
FROM trades
WHERE status = $status;

""";
command.Parameters.AddWithValue("$status", s
if (accountId.HasValue)
{
command.Parameters.AddWithValue(
"$account", accountId.Value);
}
return Convert.ToInt32(
await command.ExecuteScalarAsync());
}
}
