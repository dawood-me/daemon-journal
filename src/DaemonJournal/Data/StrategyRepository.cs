// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
using DaemonJournal.Models;
namespace DaemonJournal.Data;
public sealed class StrategyRepository
{
public async Task<int> AddAsync(Strategy strateg
{
await using var connection =
await DatabaseManager.GetConnectionAsync
await using var command = connection.CreateC
command.CommandText = """
INSERT INTO strategies
(name, description, market_type, rules,
is_active)
VALUES
($name, $description, $market, $rules, $
$active);
SELECT last_insert_rowid();
""";
Bind(command, strategy);

return Convert.ToInt32(
await command.ExecuteScalarAsync());
}
public async Task<List<Strategy>> GetAllAsync(
bool activeOnly = false)
{
var strategies = new List<Strategy>();
await using var connection =
await DatabaseManager.GetConnectionAsync
await using var command = connection.CreateC
command.CommandText = activeOnly
? "SELECT * FROM strategies WHERE is_act
BY name;"
: "SELECT * FROM strategies ORDER BY nam
await using var reader = await
command.ExecuteReaderAsync();
while (await reader.ReadAsync())
{
strategies.Add(Map(reader));
}
return strategies;
}
public async Task<Strategy?> GetByIdAsync(int id
{
await using var connection =
await DatabaseManager.GetConnectionAsync
await using var command = connection.CreateC
command.CommandText =
"SELECT * FROM strategies WHERE id = $id
command.Parameters.AddWithValue("$id", id);
await using var reader = await
command.ExecuteReaderAsync();
return await reader.ReadAsync() ? Map(reader
}
public async Task UpdateAsync(Strategy strategy)
{
await using var connection =
await DatabaseManager.GetConnectionAsync

await using var command = connection.CreateC
command.CommandText = """
UPDATE strategies
SET
name = $name,
description = $description,
market_type = $market,
rules = $rules,
timeframe = $timeframe,
is_active = $active
WHERE id = $id;
""";
Bind(command, strategy);
command.Parameters.AddWithValue("$id", strat
await command.ExecuteNonQueryAsync();
}
public async Task DeleteAsync(int id)
{
await using var connection =
await DatabaseManager.GetConnectionAsync
await using var command = connection.CreateC
command.CommandText =
"DELETE FROM strategies WHERE id = $id;"
command.Parameters.AddWithValue("$id", id);
await command.ExecuteNonQueryAsync();
}
private static void Bind(
Microsoft.Data.Sqlite.SqliteCommand command,
Strategy strategy)
{
command.Parameters.AddWithValue("$name", str
command.Parameters.AddWithValue("$descriptio
strategy.Description);
command.Parameters.AddWithValue("$market",
strategy.MarketType);
command.Parameters.AddWithValue("$rules", st
command.Parameters.AddWithValue("$timeframe"
strategy.Timeframe);
command.Parameters.AddWithValue("$active",
strategy.IsActive ? 1 : 0);
}
private static Strategy Map(

Microsoft.Data.Sqlite.SqliteDataReader reade
{
return new Strategy
{
Id = Convert.ToInt32(reader["id"]),
Name = reader["name"].ToString() ?? "",
Description = reader["description"].ToSt
MarketType = reader["market_type"].ToStr
Rules = reader["rules"].ToString() ?? ""
Timeframe = reader["timeframe"].ToString
IsActive = Convert.ToInt32(reader["is_ac
CreatedAt = DateTime.Parse(
reader["created_at"].ToString()!)
};
}
}
