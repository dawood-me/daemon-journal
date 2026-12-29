// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
using Microsoft.Data.Sqlite;
namespace DaemonJournal.Data;
public sealed class PsychologyRepository
{
private readonly string _connectionString;
public PsychologyRepository(string connectionStr
{
_connectionString = connectionString;
}
public async Task SaveAsync(
long tradeId,
int mood,
int confidence,
int sleep,
int stress,
string? notes = null)
{
Validate(mood);
Validate(confidence);
Validate(sleep);
Validate(stress);
await using var connection = new
SqliteConnection(_connectionString);
await connection.OpenAsync();
const string sql = """
INSERT INTO trade_psychology
(trade_id, mood, confidence, sleep,
VALUES
($tradeId, $mood, $confidence, $slee
$notes)
ON CONFLICT(trade_id) DO UPDATE SET
mood = excluded.mood,
confidence = excluded.confidence,
sleep = excluded.sleep,
stress = excluded.stress,
notes = excluded.notes;
""";

await using var command = new SqliteCommand(
connection);
command.Parameters.AddWithValue("$tradeId",
command.Parameters.AddWithValue("$mood", moo
command.Parameters.AddWithValue("$confidence
confidence);
command.Parameters.AddWithValue("$sleep", sl
command.Parameters.AddWithValue("$stress", s
command.Parameters.AddWithValue("$notes", (o
?? DBNull.Value);
await command.ExecuteNonQueryAsync();
}
private static void Validate(int value)
{
if (value is < 1 or > 5)
throw new ArgumentOutOfRangeException(
nameof(value),
"Psychology ratings must be between
}
}
