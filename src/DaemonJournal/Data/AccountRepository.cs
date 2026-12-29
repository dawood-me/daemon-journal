// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
using DaemonJournal.Models;
using Microsoft.Data.Sqlite;
namespace DaemonJournal.Data;

public sealed class AccountRepository
{
public async Task<int> AddAsync(Account account)
{
await using var connection =
await DatabaseManager.GetConnectionAsync
await using var command = connection.CreateC
command.CommandText = """
INSERT INTO accounts
(
name, account_type, broker, currency
initial_balance, current_balance, is_
)
VALUES
(
$name, $type, $broker, $currency,
$initial, $current, $active
);
SELECT last_insert_rowid();
""";
BindAccount(command, account);
object? result = await command.ExecuteScalar
return Convert.ToInt32(result);
}
public async Task<List<Account>> GetAllAsync()
{
var accounts = new List<Account>();
await using var connection =
await DatabaseManager.GetConnectionAsync
await using var command = connection.CreateC
command.CommandText = """
SELECT *
FROM accounts
ORDER BY is_active DESC, id DESC;
""";
await using var reader = await
command.ExecuteReaderAsync();
while (await reader.ReadAsync())
{
accounts.Add(MapAccount(reader));

}
return accounts;
}
public async Task<Account?> GetByIdAsync(int id)
{
await using var connection =
await DatabaseManager.GetConnectionAsync
await using var command = connection.CreateC
command.CommandText =
"SELECT * FROM accounts WHERE id = $id;"
command.Parameters.AddWithValue("$id", id);
await using var reader = await
command.ExecuteReaderAsync();
return await reader.ReadAsync()
? MapAccount(reader)
: null;
}
public async Task<Account?> GetActiveAsync()
{
await using var connection =
await DatabaseManager.GetConnectionAsync
await using var command = connection.CreateC
command.CommandText = """
SELECT *
FROM accounts
WHERE is_active = 1
LIMIT 1;
""";
await using var reader = await
command.ExecuteReaderAsync();
return await reader.ReadAsync()
? MapAccount(reader)
: null;
}
public async Task UpdateAsync(Account account)
{
await using var connection =
await DatabaseManager.GetConnectionAsync
await using var command = connection.CreateC

command.CommandText = """
UPDATE accounts
SET
name = $name,
account_type = $type,
broker = $broker,
currency = $currency,
initial_balance = $initial,
current_balance = $current,
updated_at = CURRENT_TIMESTAMP
WHERE id = $id;
""";
BindAccount(command, account);
command.Parameters.AddWithValue("$id", accou
await command.ExecuteNonQueryAsync();
}
public async Task SetActiveAsync(int accountId)
{
await DatabaseManager.ExecuteTransactionAsyn
async (connection, transaction) =>
{
await using var deactivate =
connection.CreateCommand();
deactivate.Transaction = transaction
deactivate.CommandText =
"UPDATE accounts SET is_active =
await deactivate.ExecuteNonQueryAsyn
await using var activate =
connection.CreateCommand();
activate.Transaction = transaction;
activate.CommandText = """
UPDATE accounts
SET is_active = 1
WHERE id = $id;
""";
activate.Parameters.AddWithValue("$i
accountId);
await activate.ExecuteNonQueryAsync(
});
}

public async Task DeleteAsync(int id)
{
await using var connection =
await DatabaseManager.GetConnectionAsync
await using var command = connection.CreateC
command.CommandText =
"DELETE FROM accounts WHERE id = $id;";
command.Parameters.AddWithValue("$id", id);
await command.ExecuteNonQueryAsync();
}
private static void BindAccount(
SqliteCommand command,
Account account)
{
command.Parameters.AddWithValue("$name", acc
command.Parameters.AddWithValue("$type",
account.AccountType);
command.Parameters.AddWithValue("$broker",
account.Broker);
command.Parameters.AddWithValue("$currency",
account.Currency);
command.Parameters.AddWithValue(
"$initial", account.InitialBalance);
command.Parameters.AddWithValue(
"$current", account.CurrentBalance);
command.Parameters.AddWithValue(
"$active", account.IsActive ? 1 : 0);
}
private static Account MapAccount(SqliteDataRead
{
return new Account
{
Id = reader.GetInt32(reader.GetOrdinal("
Name = reader["name"].ToString() ?? "",
AccountType = reader["account_type"].ToS
"Live",
Broker = reader["broker"].ToString() ??
Currency = reader["currency"].ToString()

InitialBalance =
Convert.ToDecimal(reader["initial_balance"]),
CurrentBalance =
Convert.ToDecimal(reader["current_balance"]),
IsActive = Convert.ToInt32(reader["is_ac
CreatedAt = DateTime.Parse(
reader["created_at"].ToString()!)
};
}
}
