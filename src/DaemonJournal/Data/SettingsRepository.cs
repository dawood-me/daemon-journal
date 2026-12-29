// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
using DaemonJournal.Models;
using Microsoft.Data.Sqlite;
namespace DaemonJournal.Data;
public sealed class SettingsRepository
{
public async Task SetAsync(
string key,
string value)
{
await using var connection =
await DatabaseManager.GetConnectionAsync
await using var command = connection.CreateC

command.CommandText = """
INSERT INTO app_settings
(setting_key, setting_value)
VALUES ($key, $value)
ON CONFLICT(setting_key)
DO UPDATE SET setting_value = excluded.s
""";
command.Parameters.AddWithValue("$key", key)
command.Parameters.AddWithValue("$value", va
await command.ExecuteNonQueryAsync();
}
public async Task<string?> GetAsync(string key)
{
await using var connection =
await DatabaseManager.GetConnectionAsync
await using var command = connection.CreateC
command.CommandText = """
SELECT setting_value
FROM app_settings
WHERE setting_key = $key;
""";
command.Parameters.AddWithValue("$key", key)
object? result = await command.ExecuteScalar
return result == null || result == DBNull.Va
? null
: result.ToString();
}
public async Task<Dictionary<string, string>> Ge
{
var settings = new Dictionary<string, string
await using var connection =
await DatabaseManager.GetConnectionAsync
await using var command = connection.CreateC
command.CommandText =
"SELECT setting_key, setting_value FROM
app_settings;";
await using var reader = await
command.ExecuteReaderAsync();

while (await reader.ReadAsync())
{
settings[reader.GetString(0)] =
reader.GetString(1);
}
return settings;
}
public async Task SaveSettingsAsync(AppSettings
{
var values = new Dictionary<string, string>
{
["Currency"] = settings.Currency,
["UsdToPkrRate"] = settings.UsdToPkrRate
System.Globalization.CultureInfo.InvariantCulture),
["PinLockEnabled"] =
settings.PinLockEnabled.ToString(),
["LaunchMinimized"] =
settings.LaunchMinimized.ToString(),
["StartWithWindows"] =
settings.StartWithWindows.ToString(),
["ShowTicker"] = settings.ShowTicker.ToS
["ShowSessionClock"] =
settings.ShowSessionClock.ToString(),
["NotificationsEnabled"] =
settings.NotificationsEnabled.ToString(),
["Theme"] = settings.Theme,
["DefaultAccountCurrency"] =
settings.DefaultAccountCurrency,
["DateFormat"] = settings.DateFormat,
["TimeFormat"] = settings.TimeFormat
};
await DatabaseManager.ExecuteTransactionAsyn
async (connection, transaction) =>
{
foreach (var pair in values)
{
await using var command =
connection.CreateCommand();
command.Transaction = transactio
command.CommandText = """
INSERT INTO app_settings
(setting_key, setting_value)
VALUES ($key, $value)
ON CONFLICT(setting_key)
DO UPDATE SET
setting_value =
excluded.setting_value;

""";
command.Parameters.AddWithValue(
"$key", pair.Key);
command.Parameters.AddWithValue(
"$value", pair.Value);
await command.ExecuteNonQueryAsy
}
});
}
public async Task<AppSettings> LoadSettingsAsync
{
var values = await GetAllAsync();
string Get(string key, string fallback) =>
values.TryGetValue(key, out string? valu
? value
: fallback;
bool GetBool(string key, bool fallback)
{
return bool.TryParse(
Get(key, fallback.ToString()),
out bool result)
? result
: fallback;
}
decimal GetDecimal(string key, decimal fallb
{
return decimal.TryParse(
Get(key, fallback.ToString(
System.Globalization.CultureInfo.InvariantCulture)),
System.Globalization.NumberStyles.An
System.Globalization.CultureInfo.Inv
out decimal result)
? result
: fallback;
}
return new AppSettings
{
Currency = Get("Currency", "USD"),
UsdToPkrRate = GetDecimal(
"UsdToPkrRate", 280m),
PinLockEnabled = GetBool(
"PinLockEnabled", false),

LaunchMinimized = GetBool(
"LaunchMinimized", false),
StartWithWindows = GetBool(
"StartWithWindows", false),
ShowTicker = GetBool(
"ShowTicker", true),
ShowSessionClock = GetBool(
"ShowSessionClock", true),
NotificationsEnabled = GetBool(
"NotificationsEnabled", true),
Theme = Get("Theme", "Light"),
DefaultAccountCurrency = Get(
"DefaultAccountCurrency", "USD"),
DateFormat = Get(
"DateFormat", "dd MMM yyyy"),
TimeFormat = Get(
"TimeFormat", "HH:mm:ss")
};
}
public async Task DeleteAsync(string key)
{
await using var connection =
await DatabaseManager.GetConnectionAsync
await using var command = connection.CreateC
command.CommandText =
"DELETE FROM app_settings WHERE setting_
command.Parameters.AddWithValue("$key", key)
await command.ExecuteNonQueryAsync();
}
}
