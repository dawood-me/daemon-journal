// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
using DaemonJournal.Models;
namespace DaemonJournal.Data;
public sealed class WatchlistRepository
{
public async Task<int> AddAsync(WatchlistItem it
{
await using var connection =
await DatabaseManager.GetConnectionAsync
await using var command = connection.CreateC
command.CommandText = """
INSERT INTO watchlist
(
symbol,
display_name,
asset_type,
target_price,
alert_enabled,
notes
)
VALUES
(
$symbol,
$name,
$type,
$target,

$alert,
$notes
);
SELECT last_insert_rowid();
""";
Bind(command, item);
return Convert.ToInt32(
await command.ExecuteScalarAsync());
}
public async Task<List<WatchlistItem>> GetAllAsy
{
var items = new List<WatchlistItem>();
await using var connection =
await DatabaseManager.GetConnectionAsync
await using var command = connection.CreateC
command.CommandText =
"SELECT * FROM watchlist ORDER BY symbol
await using var reader = await
command.ExecuteReaderAsync();
while (await reader.ReadAsync())
{
items.Add(Map(reader));
}
return items;
}
public async Task UpdateAsync(WatchlistItem item
{
await using var connection =
await DatabaseManager.GetConnectionAsync
await using var command = connection.CreateC
command.CommandText = """
UPDATE watchlist
SET
symbol = $symbol,
display_name = $name,
asset_type = $type,
target_price = $target,
alert_enabled = $alert,
notes = $notes
WHERE id = $id;

""";
Bind(command, item);
command.Parameters.AddWithValue("$id", item.
await command.ExecuteNonQueryAsync();
}
public async Task DeleteAsync(int id)
{
await using var connection =
await DatabaseManager.GetConnectionAsync
await using var command = connection.CreateC
command.CommandText =
"DELETE FROM watchlist WHERE id = $id;";
command.Parameters.AddWithValue("$id", id);
await command.ExecuteNonQueryAsync();
}
public async Task<bool> ExistsAsync(string symbo
{
int count = await DatabaseManager.ScalarAsyn
"""
SELECT COUNT(*)
FROM watchlist
WHERE symbol = $symbol;
""",
new Microsoft.Data.Sqlite.SqliteParamete
"$symbol", symbol)) ?? 0;
return count > 0;
}
private static void Bind(
Microsoft.Data.Sqlite.SqliteCommand command,
WatchlistItem item)
{
command.Parameters.AddWithValue("$symbol", i
command.Parameters.AddWithValue("$name",
item.DisplayName);
command.Parameters.AddWithValue("$type", ite
command.Parameters.AddWithValue(
"$target",
(object?)item.TargetPrice ?? DBNull.Valu
command.Parameters.AddWithValue(
"$alert", item.AlertEnabled ? 1 : 0);

command.Parameters.AddWithValue("$notes", it
}
private static WatchlistItem Map(
Microsoft.Data.Sqlite.SqliteDataReader reade
{
return new WatchlistItem
{
Id = Convert.ToInt32(reader["id"]),
Symbol = reader["symbol"].ToString() ??
DisplayName = reader["display_name"].ToS
AssetType = reader["asset_type"].ToStrin
"Forex",
TargetPrice = reader["target_price"] ==
? null
: Convert.ToDecimal(reader["target_p
AlertEnabled =
Convert.ToInt32(reader["alert_enabled"]) == 1,
Notes = reader["notes"].ToString() ?? ""
CreatedAt = DateTime.Parse(
reader["created_at"].ToString()!)
};
}
}
