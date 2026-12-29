// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
using DaemonJournal.Models;
using Microsoft.Data.Sqlite;
namespace DaemonJournal.Data;
public sealed class TradeRepository
{
public async Task<int> AddAsync(Trade trade)
{
await using var connection =
await DatabaseManager.GetConnectionAsync
await using var command = connection.CreateC
command.CommandText = """
INSERT INTO trades
(
account_id,
strategy_id,
symbol,
direction,
status,
entry_price,
stop_loss,
take_profit,
exit_price,
lot_size,
risk_percent,

risk_amount,
reward_amount,
profit_loss,
pips,
r_multiple,
commission,
swap,
setup_grade,
trade_session,
entry_time,
exit_time,
notes
)
VALUES
(
$account,
$strategy,
$symbol,
$direction,
$status,
$entry,
$sl,
$tp,
$exit,
$lot,
$riskPercent,
$riskAmount,
$reward,
$profit,
$pips,
$r,
$commission,
$swap,
$grade,
$session,
$entryTime,
$exitTime,
$notes
);
SELECT last_insert_rowid();
""";
BindTrade(command, trade);
return Convert.ToInt32(
await command.ExecuteScalarAsync());
}
public async Task<List<Trade>> GetAllAsync(
int? accountId = null)
{
var trades = new List<Trade>();

await using var connection =
await DatabaseManager.GetConnectionAsync
await using var command = connection.CreateC
command.CommandText = accountId.HasValue
? """
SELECT * FROM trades
WHERE account_id = $account
ORDER BY created_at DESC;
"""
: """
SELECT * FROM trades
ORDER BY created_at DESC;
""";
if (accountId.HasValue)
{
command.Parameters.AddWithValue(
"$account", accountId.Value);
}
await using var reader = await
command.ExecuteReaderAsync();
while (await reader.ReadAsync())
{
trades.Add(MapTrade(reader));
}
return trades;
}
public async Task<List<Trade>> GetByStatusAsync(
string status,
int? accountId = null)
{
var trades = new List<Trade>();
await using var connection =
await DatabaseManager.GetConnectionAsync
await using var command = connection.CreateC
command.CommandText = accountId.HasValue
? """
SELECT * FROM trades
WHERE status = $status
AND account_id = $account
ORDER BY created_at DESC;
"""
: """

SELECT * FROM trades
WHERE status = $status
ORDER BY created_at DESC;
""";
command.Parameters.AddWithValue("$status", s
if (accountId.HasValue)
{
command.Parameters.AddWithValue(
"$account", accountId.Value);
}
await using var reader = await
command.ExecuteReaderAsync();
while (await reader.ReadAsync())
{
trades.Add(MapTrade(reader));
}
return trades;
}
public async Task<Trade?> GetByIdAsync(int id)
{
await using var connection =
await DatabaseManager.GetConnectionAsync
await using var command = connection.CreateC
command.CommandText =
"SELECT * FROM trades WHERE id = $id;";
command.Parameters.AddWithValue("$id", id);
await using var reader = await
command.ExecuteReaderAsync();
return await reader.ReadAsync()
? MapTrade(reader)
: null;
}
public async Task UpdateAsync(Trade trade)
{
await using var connection =
await DatabaseManager.GetConnectionAsync
await using var command = connection.CreateC
command.CommandText = """
UPDATE trades

SET
strategy_id = $strategy,
symbol = $symbol,
direction = $direction,
status = $status,
entry_price = $entry,
stop_loss = $sl,
take_profit = $tp,
exit_price = $exit,
lot_size = $lot,
risk_percent = $riskPercent,
risk_amount = $riskAmount,
reward_amount = $reward,
profit_loss = $profit,
pips = $pips,
r_multiple = $r,
commission = $commission,
swap = $swap,
setup_grade = $grade,
trade_session = $session,
entry_time = $entryTime,
exit_time = $exitTime,
notes = $notes,
updated_at = CURRENT_TIMESTAMP
WHERE id = $id;
""";
BindTrade(command, trade);
command.Parameters.AddWithValue("$id", trade
await command.ExecuteNonQueryAsync();
}
public async Task CloseTradeAsync(
int tradeId,
decimal exitPrice,
decimal profitLoss,
decimal pips,
decimal rMultiple,
decimal commission = 0,
decimal swap = 0)
{
await using var connection =
await DatabaseManager.GetConnectionAsync
await using var transaction =
await connection.BeginTransactionAsync()
try
{
await using var command = connection.Cre

command.Transaction = (SqliteTransaction
command.CommandText = """
UPDATE trades
SET
status = 'Closed',
exit_price = $exit,
profit_loss = $profit,
pips = $pips,
r_multiple = $r,
commission = $commission,
swap = $swap,
exit_time = $time,
updated_at = CURRENT_TIMESTAMP
WHERE id = $id
AND status = 'Open';
""";
command.Parameters.AddWithValue("$exit",
command.Parameters.AddWithValue("$profit
profitLoss);
command.Parameters.AddWithValue("$pips",
command.Parameters.AddWithValue("$r", rM
command.Parameters.AddWithValue("$commis
commission);
command.Parameters.AddWithValue("$swap",
command.Parameters.AddWithValue("$time",
DateTime.Now.ToString("O"));
command.Parameters.AddWithValue("$id", t
int affected = await command.ExecuteNonQ
if (affected != 1)
{
throw new InvalidOperationException(
"Trade was not found or is not o
}
await transaction.CommitAsync();
}
catch
{
await transaction.RollbackAsync();
throw;
}
}
public async Task DeleteAsync(int id)
{
await using var connection =
await DatabaseManager.GetConnectionAsync
await using var command = connection.CreateC

command.CommandText =
"DELETE FROM trades WHERE id = $id;";
command.Parameters.AddWithValue("$id", id);
await command.ExecuteNonQueryAsync();
}
public async Task<List<Trade>> SearchAsync(
string searchText,
string? symbol = null,
string? grade = null)
{
var trades = new List<Trade>();
await using var connection =
await DatabaseManager.GetConnectionAsync
await using var command = connection.CreateC
command.CommandText = """
SELECT * FROM trades
WHERE
(
symbol LIKE $search
OR notes LIKE $search
OR setup_grade LIKE $search
)
AND ($symbol IS NULL OR symbol = $sy
AND ($grade IS NULL OR setup_grade =
ORDER BY created_at DESC;
""";
command.Parameters.AddWithValue(
"$search", $"%{searchText}%");
command.Parameters.AddWithValue(
"$symbol", (object?)symbol ?? DBNull.Val
command.Parameters.AddWithValue(
"$grade", (object?)grade ?? DBNull.Value
await using var reader = await
command.ExecuteReaderAsync();
while (await reader.ReadAsync())
{
trades.Add(MapTrade(reader));
}
return trades;
}

private static void BindTrade(
SqliteCommand command,
Trade trade)
{
command.Parameters.AddWithValue("$account",
trade.AccountId);
command.Parameters.AddWithValue(
"$strategy", (object?)trade.StrategyId ?
DBNull.Value);
command.Parameters.AddWithValue("$symbol", t
command.Parameters.AddWithValue("$direction"
trade.Direction);
command.Parameters.AddWithValue("$status", t
command.Parameters.AddWithValue("$entry",
trade.EntryPrice);
command.Parameters.AddWithValue("$sl", trade
command.Parameters.AddWithValue("$tp", trade
command.Parameters.AddWithValue(
"$exit", (object?)trade.ExitPrice ?? DBN
command.Parameters.AddWithValue("$lot", trad
command.Parameters.AddWithValue("$riskPercen
trade.RiskPercent);
command.Parameters.AddWithValue("$riskAmount
trade.RiskAmount);
command.Parameters.AddWithValue("$reward",
trade.RewardAmount);
command.Parameters.AddWithValue("$profit",
trade.ProfitLoss);
command.Parameters.AddWithValue("$pips", tra
command.Parameters.AddWithValue("$r", trade.
command.Parameters.AddWithValue("$commission
trade.Commission);
command.Parameters.AddWithValue("$swap", tra
command.Parameters.AddWithValue("$grade",
trade.SetupGrade);
command.Parameters.AddWithValue("$session",
trade.TradeSession);
command.Parameters.AddWithValue(
"$entryTime",
trade.EntryTime?.ToString("O") ??
(object)DBNull.Value);
command.Parameters.AddWithValue(
"$exitTime",
trade.ExitTime?.ToString("O") ??
(object)DBNull.Value);

command.Parameters.AddWithValue("$notes", tr
}
private static Trade MapTrade(SqliteDataReader r
{
int Ord(string name) => reader.GetOrdinal(na
decimal DecimalValue(string name) =>
Convert.ToDecimal(reader[name] == DBNull
? 0
: reader[name]);
string StringValue(string name) =>
reader[name] == DBNull.Value
? string.Empty
: reader[name].ToString() ?? string.
DateTime? DateValue(string name)
{
return reader[name] == DBNull.Value
? null
: DateTime.Parse(StringValue(name));
}
return new Trade
{
Id = reader.GetInt32(Ord("id")),
AccountId = reader.GetInt32(Ord("account_
StrategyId = reader["strategy_id"] == DB
? null
: Convert.ToInt32(reader["strategy_i
Symbol = StringValue("symbol"),
Direction = StringValue("direction"),
Status = StringValue("status"),
EntryPrice = DecimalValue("entry_price")
StopLoss = DecimalValue("stop_loss"),
TakeProfit = DecimalValue("take_profit")
ExitPrice = reader["exit_price"] == DBNu
? null
: DecimalValue("exit_price"),
LotSize = DecimalValue("lot_size"),
RiskPercent = DecimalValue("risk_percent
RiskAmount = DecimalValue("risk_amount")
RewardAmount = DecimalValue("reward_amou
ProfitLoss = DecimalValue("profit_loss")
Pips = DecimalValue("pips"),
RMultiple = DecimalValue("r_multiple"),

Commission = DecimalValue("commission"),
Swap = DecimalValue("swap"),
SetupGrade = StringValue("setup_grade"),
TradeSession = StringValue("trade_sessio
EntryTime = DateValue("entry_time"),
ExitTime = DateValue("exit_time"),
Notes = StringValue("notes"),
CreatedAt = DateTime.Parse(
StringValue("created_at")),
UpdatedAt = DateValue("updated_at")
};
}
}
