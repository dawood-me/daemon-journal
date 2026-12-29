// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
using DaemonJournal.Core;
using Microsoft.Data.Sqlite;
namespace DaemonJournal.Data;
public static class DatabaseInitializer
{
public static async Task InitializeAsync()
{
if (string.IsNullOrWhiteSpace(AppPaths.Datab
AppPaths.Initialize();
await using var connection =
await DatabaseManager.GetConnectionAsync
await using (var pragma = connection.CreateC
{
pragma.CommandText = """
PRAGMA journal_mode = WAL;
PRAGMA synchronous = NORMAL;
PRAGMA foreign_keys = ON;
PRAGMA busy_timeout = 5000;
""";
await pragma.ExecuteNonQueryAsync();
}
await using var transaction =
await connection.BeginTransactionAsync()
try
{
await using var command = connection.Cre
command.Transaction = (SqliteTransaction
command.CommandText = DatabaseSchema.Cre

await command.ExecuteNonQueryAsync();
await SeedDefaultSettingsAsync(
connection,
(SqliteTransaction)transaction);
await SeedDefaultAccountAsync(
connection,
(SqliteTransaction)transaction);
await command.DisposeAsync();
await transaction.CommitAsync();
}
catch
{
await transaction.RollbackAsync();
throw;
}
}
private static async Task SeedDefaultSettingsAsy
SqliteConnection connection,
SqliteTransaction transaction)
{
string[,] defaults =
{
{ "Currency", "USD" },
{ "UsdToPkrRate", "280" },
{ "Theme", "Light" },
{ "ShowTicker", "true" },
{ "ShowSessionClock", "true" },
{ "NotificationsEnabled", "true" }
};
for (int i = 0; i < defaults.GetLength(0); i
{
await using var command = connection.Cre
command.Transaction = transaction;
command.CommandText = """
INSERT OR IGNORE INTO app_settings
(setting_key, setting_value)
VALUES ($key, $value);
""";
command.Parameters.AddWithValue(
"$key", defaults[i, 0]);
command.Parameters.AddWithValue(
"$value", defaults[i, 1]);

await command.ExecuteNonQueryAsync();
}
}
private static async Task SeedDefaultAccountAsyn
SqliteConnection connection,
SqliteTransaction transaction)
{
await using var command = connection.CreateC
command.Transaction = transaction;
command.CommandText = """
INSERT INTO accounts
(
name,
account_type,
currency,
initial_balance,
current_balance,
is_active
)
SELECT
'Main Account',
'Live',
'USD',
12480,
12480,
1
WHERE NOT EXISTS (
SELECT 1 FROM accounts
);
""";
await command.ExecuteNonQueryAsync();
}
}
