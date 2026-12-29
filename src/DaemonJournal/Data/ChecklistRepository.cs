// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
using Microsoft.Data.Sqlite;
namespace DaemonJournal.Data;
public sealed class ChecklistRepository
{
private readonly string _connectionString;
public ChecklistRepository(string connectionStri
{
_connectionString = connectionString;
}
public async Task SaveAsync(
long tradeId,
bool htfBias,
bool liquiditySweep,
bool choch,
bool fvg,
bool killzone)
{
await using var connection = new
SqliteConnection(_connectionString);
await connection.OpenAsync();
const string sql = """
INSERT INTO trade_checklists
(trade_id, htf_bias, liquidity_sweep
killzone)
VALUES
($tradeId, $htfBias, $liquiditySweep
$fvg, $killzone)
ON CONFLICT(trade_id) DO UPDATE SET
htf_bias = excluded.htf_bias,
liquidity_sweep = excluded.liquidity_
choch = excluded.choch,
fvg = excluded.fvg,
killzone = excluded.killzone;
""";
await using var command = new SqliteCommand(
connection);
command.Parameters.AddWithValue("$tradeId",
command.Parameters.AddWithValue("$htfBias",
0);
command.Parameters.AddWithValue("$liquiditySw
liquiditySweep ? 1 : 0);
command.Parameters.AddWithValue("$choch", ch
command.Parameters.AddWithValue("$fvg", fvg
command.Parameters.AddWithValue("$killzone",
: 0);

await command.ExecuteNonQueryAsync();
}
}
