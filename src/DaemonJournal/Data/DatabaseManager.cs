// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
using Microsoft.Data.Sqlite;
using DaemonJournal.Core;
namespace DaemonJournal.Data;
public static class DatabaseManager
{
private static string ConnectionString =>

new SqliteConnectionStringBuilder
{
DataSource = AppPaths.DatabasePath,
Mode = SqliteOpenMode.ReadWriteCreate,
Cache = SqliteCacheMode.Shared,
Pooling = true,
ForeignKeys = true
}.ToString();
public static async Task<SqliteConnection>
GetConnectionAsync()
{
var connection = new SqliteConnection(Connec
await connection.OpenAsync();
await using var command = connection.CreateC
command.CommandText = "PRAGMA foreign_keys =
await command.ExecuteNonQueryAsync();
return connection;
}
public static async Task ExecuteAsync(
string sql,
params SqliteParameter[] parameters)
{
await using var connection =
await GetConnectionAsync();
await using var command = connection.CreateC
command.CommandText = sql;
foreach (var parameter in parameters)
{
command.Parameters.Add(parameter);
}
await command.ExecuteNonQueryAsync();
}
public static async Task<T?> ScalarAsync<T>(
string sql,
params SqliteParameter[] parameters)
{
await using var connection =
await GetConnectionAsync();
await using var command = connection.CreateC

command.CommandText = sql;
foreach (var parameter in parameters)
{
command.Parameters.Add(parameter);
}
object? result = await command.ExecuteScalar
if (result == null || result == DBNull.Value
return default;
return (T)Convert.ChangeType(
result,
Nullable.GetUnderlyingType(typeof(T)) ??
}
public static async Task ExecuteTransactionAsync
Func<SqliteConnection, SqliteTransaction, Ta
{
await using var connection =
await GetConnectionAsync();
await using var transaction =
await connection.BeginTransactionAsync()
try
{
await action(
connection,
(SqliteTransaction)transaction);
await transaction.CommitAsync();
}
catch
{
await transaction.RollbackAsync();
throw;
}
}
public static async Task CheckpointAsync()
{
await using var connection =
await GetConnectionAsync();
await using var command = connection.CreateC
command.CommandText = "PRAGMA wal_checkpoint
await command.ExecuteNonQueryAsync();
}

public static async Task OptimizeAsync()
{
await using var connection =
await GetConnectionAsync();
await using var command = connection.CreateC
command.CommandText = "PRAGMA optimize;";
await command.ExecuteNonQueryAsync();
}
}
