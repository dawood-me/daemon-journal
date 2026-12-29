using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace DaemonJournal;

internal static class JournalStore
{
	private static string DatabasePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Daemon Journal", "journal.db");

	private static string ConnectionString => "Data Source=" + DatabasePath + ";Mode=ReadWriteCreate";

	public static string PathName => DatabasePath;

	public static SqliteConnection Open()
	{
		SqliteConnection sqliteConnection = new SqliteConnection(ConnectionString);
		sqliteConnection.Open();
		return sqliteConnection;
	}

	public static void Initialize()
	{
		Directory.CreateDirectory(Path.GetDirectoryName(DatabasePath));
		using SqliteConnection sqliteConnection = Open();
		sqliteConnection.Execute("CREATE TABLE IF NOT EXISTS accounts(name TEXT PRIMARY KEY,type TEXT,balance REAL,currency TEXT,leverage REAL);\nCREATE TABLE IF NOT EXISTS strategies(name TEXT PRIMARY KEY,state TEXT,rules TEXT,notes TEXT);");
		EnsureColumns(sqliteConnection, "accounts", new(string, string)[4]
		{
			("type", "TEXT DEFAULT 'Live'"),
			("balance", "REAL DEFAULT 0"),
			("currency", "TEXT DEFAULT 'USD'"),
			("leverage", "REAL DEFAULT 100")
		});
		EnsureColumns(sqliteConnection, "strategies", new(string, string)[3]
		{
			("state", "TEXT DEFAULT 'Active'"),
			("rules", "TEXT DEFAULT ''"),
			("notes", "TEXT DEFAULT ''")
		});
		sqliteConnection.Execute("CREATE TABLE IF NOT EXISTS trades(id INTEGER PRIMARY KEY AUTOINCREMENT,symbol TEXT);");
		EnsureColumns(sqliteConnection, "trades", new(string, string)[27]
		{
			("direction", "TEXT DEFAULT 'Buy'"),
			("state", "TEXT DEFAULT 'Closed'"),
			("account", "TEXT DEFAULT 'Live'"),
			("strategy", "TEXT DEFAULT ''"),
			("session", "TEXT DEFAULT 'London'"),
			("grade", "TEXT DEFAULT 'C'"),
			("entry", "REAL DEFAULT 0"),
			("stop", "REAL DEFAULT 0"),
			("target", "REAL DEFAULT 0"),
			("exit", "REAL DEFAULT 0"),
			("lots", "REAL DEFAULT 0"),
			("risk_pct", "REAL DEFAULT 1"),
			("spread", "REAL DEFAULT 0"),
			("swap", "REAL DEFAULT 0"),
			("commission", "REAL DEFAULT 0"),
			("pnl", "REAL DEFAULT 0"),
			("mood", "REAL DEFAULT 3"),
			("confidence", "REAL DEFAULT 3"),
			("sleep", "REAL DEFAULT 3"),
			("stress", "REAL DEFAULT 2"),
			("followed", "INTEGER DEFAULT 1"),
			("emotion", "TEXT DEFAULT 'Calm'"),
			("mistakes", "TEXT DEFAULT ''"),
			("notes_rtf", "TEXT DEFAULT ''"),
			("checklist", "INTEGER DEFAULT 0"),
			("opened", "TEXT DEFAULT ''"),
			("closed", "TEXT DEFAULT ''")
		});
		using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
		sqliteCommand.CommandText = "\nPRAGMA journal_mode=WAL;\nCREATE TABLE IF NOT EXISTS trades(id INTEGER PRIMARY KEY AUTOINCREMENT,symbol TEXT,direction TEXT,state TEXT,account TEXT,strategy TEXT,session TEXT,grade TEXT,entry REAL,stop REAL,target REAL,exit REAL,lots REAL,risk_pct REAL,spread REAL,swap REAL,commission REAL,pnl REAL,mood REAL,confidence REAL,sleep REAL,stress REAL,followed INTEGER,emotion TEXT,mistakes TEXT,notes_rtf TEXT,checklist INTEGER,opened TEXT,closed TEXT);\nCREATE TABLE IF NOT EXISTS accounts(name TEXT PRIMARY KEY,type TEXT,balance REAL,currency TEXT,leverage REAL);\nCREATE TABLE IF NOT EXISTS strategies(name TEXT PRIMARY KEY,state TEXT,rules TEXT,notes TEXT);\nCREATE TABLE IF NOT EXISTS watchlist(symbol TEXT PRIMARY KEY);\nCREATE TABLE IF NOT EXISTS settings(key TEXT PRIMARY KEY,value TEXT);\nCREATE TABLE IF NOT EXISTS reviews(day TEXT PRIMARY KEY,well TEXT,mistake TEXT,focus TEXT);\nCREATE TABLE IF NOT EXISTS flows(id INTEGER PRIMARY KEY AUTOINCREMENT,account TEXT,day TEXT,type TEXT,amount REAL,note TEXT);\nCREATE TABLE IF NOT EXISTS alerts(id INTEGER PRIMARY KEY AUTOINCREMENT,symbol TEXT,condition TEXT,price REAL,enabled INTEGER DEFAULT 1);\nINSERT OR IGNORE INTO accounts(name,type,balance,currency,leverage) VALUES('Live','Live',12480,'USD',100),('Demo','Demo',50000,'USD',100),('Prop','Prop',50000,'USD',100);\nINSERT OR IGNORE INTO strategies(name,state,rules,notes) VALUES('London Sweep','Active','HTF bias aligned\\nLiquidity swept\\nCHoCH confirmed\\nFVG at entry\\nInside killzone',''),('NY Reversal','Active','',''),('Asia Range Break','Testing','',''),('Old Breaker Model','Retired','','');\nINSERT OR IGNORE INTO watchlist(symbol) VALUES('XAUUSD'),('EURUSD'),('GBPUSD'),('US30'),('NAS100'),('BTCUSD'),('NVDA'),('OGDC');\nINSERT OR IGNORE INTO settings(key,value) VALUES('currency','USD'),('activeAccount','Live'),('theme','Light'),('timezone','Asia/Karachi'),('usdPkrRate',''),('pin',''),('dailyLimit','600'),('maxTrades','5'),('backup','');";
		sqliteCommand.ExecuteNonQuery();
	}

	private static void EnsureColumns(SqliteConnection c, string table, (string Name, string Definition)[] columns)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		using (SqliteCommand sqliteCommand = c.CreateCommand())
		{
			sqliteCommand.CommandText = "PRAGMA table_info(" + table + ")";
			using SqliteDataReader sqliteDataReader = sqliteCommand.ExecuteReader();
			while (sqliteDataReader.Read())
			{
				hashSet.Add(sqliteDataReader.GetString(1));
			}
		}
		for (int i = 0; i < columns.Length; i++)
		{
			(string, string) tuple = columns[i];
			if (!hashSet.Contains(tuple.Item1))
			{
				c.Execute("ALTER TABLE " + table + " ADD COLUMN " + tuple.Item1 + " " + tuple.Item2);
			}
		}
	}

	public static string Get(string key, string fallback = "")
	{
		using SqliteConnection sqliteConnection = Open();
		using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
		sqliteCommand.CommandText = "SELECT value FROM settings WHERE key=$k";
		sqliteCommand.Parameters.AddWithValue("$k", key);
		return sqliteCommand.ExecuteScalar()?.ToString() ?? fallback;
	}

	public static void Set(string key, string value)
	{
		using SqliteConnection sqliteConnection = Open();
		using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
		sqliteCommand.CommandText = "INSERT INTO settings(key,value) VALUES($k,$v) ON CONFLICT(key) DO UPDATE SET value=excluded.value";
		sqliteCommand.Parameters.AddWithValue("$k", key);
		sqliteCommand.Parameters.AddWithValue("$v", value);
		sqliteCommand.ExecuteNonQuery();
	}

	public static List<TradeRecord> Trades(string? state = null)
	{
		using SqliteConnection sqliteConnection = Open();
		using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
		sqliteCommand.CommandText = "SELECT id,symbol,direction,state,account,strategy,session,grade,entry,stop,target,exit,lots,risk_pct,spread,swap,commission,pnl,mood,confidence,sleep,stress,followed,emotion,mistakes,notes_rtf,checklist,opened,closed FROM trades" + (string.IsNullOrEmpty(state) ? "" : " WHERE state=$s") + " ORDER BY opened DESC";
		if (!string.IsNullOrEmpty(state))
		{
			sqliteCommand.Parameters.AddWithValue("$s", state);
		}
		using SqliteDataReader sqliteDataReader = sqliteCommand.ExecuteReader();
		List<TradeRecord> list = new List<TradeRecord>();
		while (sqliteDataReader.Read())
		{
			list.Add(ReadTrade(sqliteDataReader));
		}
		return list;
	}

	private static double N(SqliteDataReader r, int i)
	{
		if (!r.IsDBNull(i))
		{
			return r.GetDouble(i);
		}
		return 0.0;
	}

	private static string S(SqliteDataReader r, int i)
	{
		if (!r.IsDBNull(i))
		{
			return r.GetString(i);
		}
		return "";
	}

	private static TradeRecord ReadTrade(SqliteDataReader r)
	{
		DateTime result;
		DateTime result2;
		return new TradeRecord
		{
			Id = r.GetInt64(0),
			Symbol = S(r, 1),
			Direction = S(r, 2),
			State = S(r, 3),
			Account = S(r, 4),
			Strategy = S(r, 5),
			Session = S(r, 6),
			Grade = S(r, 7),
			Entry = N(r, 8),
			Stop = N(r, 9),
			Target = N(r, 10),
			Exit = N(r, 11),
			Lots = N(r, 12),
			RiskPercent = N(r, 13),
			Spread = N(r, 14),
			Swap = N(r, 15),
			Commission = N(r, 16),
			Pnl = N(r, 17),
			Mood = N(r, 18),
			Confidence = N(r, 19),
			Sleep = N(r, 20),
			Stress = N(r, 21),
			FollowedRules = (N(r, 22) != 0.0),
			Emotion = S(r, 23),
			Mistakes = S(r, 24),
			NotesRtf = S(r, 25),
			Checklist = (int)N(r, 26),
			Opened = (DateTime.TryParse(S(r, 27), out result) ? result : DateTime.Now),
			Closed = (DateTime.TryParse(S(r, 28), out result2) ? new DateTime?(result2) : ((DateTime?)null))
		};
	}

	public static void Save(TradeRecord t)
	{
		using SqliteConnection sqliteConnection = Open();
		using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
		sqliteCommand.CommandText = "INSERT INTO trades(id,symbol,direction,state,account,strategy,session,grade,entry,stop,target,exit,lots,risk_pct,spread,swap,commission,pnl,mood,confidence,sleep,stress,followed,emotion,mistakes,notes_rtf,checklist,opened,closed) VALUES($id,$symbol,$direction,$state,$account,$strategy,$session,$grade,$entry,$stop,$target,$exit,$lots,$risk,$spread,$swap,$commission,$pnl,$mood,$confidence,$sleep,$stress,$followed,$emotion,$mistakes,$notes,$check,$opened,$closed) ON CONFLICT(id) DO UPDATE SET symbol=excluded.symbol,direction=excluded.direction,state=excluded.state,account=excluded.account,strategy=excluded.strategy,session=excluded.session,grade=excluded.grade,entry=excluded.entry,stop=excluded.stop,target=excluded.target,exit=excluded.exit,lots=excluded.lots,risk_pct=excluded.risk_pct,spread=excluded.spread,swap=excluded.swap,commission=excluded.commission,pnl=excluded.pnl,mood=excluded.mood,confidence=excluded.confidence,sleep=excluded.sleep,stress=excluded.stress,followed=excluded.followed,emotion=excluded.emotion,mistakes=excluded.mistakes,notes_rtf=excluded.notes_rtf,checklist=excluded.checklist,opened=excluded.opened,closed=excluded.closed";
		sqliteCommand.Parameters.AddWithValue("$id", t.Id);
		sqliteCommand.Parameters.AddWithValue("$symbol", t.Symbol);
		sqliteCommand.Parameters.AddWithValue("$direction", t.Direction);
		sqliteCommand.Parameters.AddWithValue("$state", t.State);
		sqliteCommand.Parameters.AddWithValue("$account", t.Account);
		sqliteCommand.Parameters.AddWithValue("$strategy", t.Strategy);
		sqliteCommand.Parameters.AddWithValue("$session", t.Session);
		sqliteCommand.Parameters.AddWithValue("$grade", t.Grade);
		sqliteCommand.Parameters.AddWithValue("$entry", t.Entry);
		sqliteCommand.Parameters.AddWithValue("$stop", t.Stop);
		sqliteCommand.Parameters.AddWithValue("$target", t.Target);
		sqliteCommand.Parameters.AddWithValue("$exit", t.Exit);
		sqliteCommand.Parameters.AddWithValue("$lots", t.Lots);
		sqliteCommand.Parameters.AddWithValue("$risk", t.RiskPercent);
		sqliteCommand.Parameters.AddWithValue("$spread", t.Spread);
		sqliteCommand.Parameters.AddWithValue("$swap", t.Swap);
		sqliteCommand.Parameters.AddWithValue("$commission", t.Commission);
		sqliteCommand.Parameters.AddWithValue("$pnl", t.Pnl);
		sqliteCommand.Parameters.AddWithValue("$mood", t.Mood);
		sqliteCommand.Parameters.AddWithValue("$confidence", t.Confidence);
		sqliteCommand.Parameters.AddWithValue("$sleep", t.Sleep);
		sqliteCommand.Parameters.AddWithValue("$stress", t.Stress);
		sqliteCommand.Parameters.AddWithValue("$followed", t.FollowedRules ? 1 : 0);
		sqliteCommand.Parameters.AddWithValue("$emotion", t.Emotion);
		sqliteCommand.Parameters.AddWithValue("$mistakes", t.Mistakes);
		sqliteCommand.Parameters.AddWithValue("$notes", t.NotesRtf);
		sqliteCommand.Parameters.AddWithValue("$check", t.Checklist);
		sqliteCommand.Parameters.AddWithValue("$opened", t.Opened.ToString("O"));
		sqliteCommand.Parameters.AddWithValue("$closed", ((object)t.Closed?.ToString("O")) ?? ((object)DBNull.Value));
		sqliteCommand.ExecuteNonQuery();
		if (t.Id == 0L)
		{
			t.Id = sqliteConnection.LastInsertRowId;
		}
	}

	public static void Delete(long id)
	{
		using SqliteConnection sqliteConnection = Open();
		using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
		sqliteCommand.CommandText = "DELETE FROM trades WHERE id=$i";
		sqliteCommand.Parameters.AddWithValue("$i", id);
		sqliteCommand.ExecuteNonQuery();
	}

	public static List<string> Names(string table, string column)
	{
		using SqliteConnection sqliteConnection = Open();
		using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
		sqliteCommand.CommandText = $"SELECT {column} FROM {table} ORDER BY {column}";
		using SqliteDataReader sqliteDataReader = sqliteCommand.ExecuteReader();
		List<string> list = new List<string>();
		while (sqliteDataReader.Read())
		{
			list.Add(sqliteDataReader.GetString(0));
		}
		return list;
	}

	public static double Balance(string account)
	{
		using SqliteConnection sqliteConnection = Open();
		using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
		sqliteCommand.CommandText = "SELECT balance FROM accounts WHERE name=$n";
		sqliteCommand.Parameters.AddWithValue("$n", account);
		return Convert.ToDouble(sqliteCommand.ExecuteScalar() ?? ((object)0));
	}

	public static double Equity(string account)
	{
		return Balance(account) + (from t in Trades("Closed")
			where t.Account == account
			select t).Sum((TradeRecord t) => t.Pnl);
	}

	public static double Spec(string symbol, string key, double fallback)
	{
		if (!double.TryParse(Get("spec." + symbol.ToUpperInvariant() + "." + key), NumberStyles.Any, CultureInfo.InvariantCulture, out var result) || !(result > 0.0))
		{
			return fallback;
		}
		return result;
	}

	public static void SaveFlow(string account, double amount, string note)
	{
		using SqliteConnection sqliteConnection = Open();
		using SqliteTransaction sqliteTransaction = sqliteConnection.BeginTransaction();
		using (SqliteCommand sqliteCommand = sqliteConnection.CreateCommand())
		{
			sqliteCommand.Transaction = sqliteTransaction;
			sqliteCommand.CommandText = "INSERT INTO flows(account,day,type,amount,note) VALUES($a,$d,$t,$v,$n)";
			sqliteCommand.Parameters.AddWithValue("$a", account);
			sqliteCommand.Parameters.AddWithValue("$d", DateTime.Today.ToString("yyyy-MM-dd"));
			sqliteCommand.Parameters.AddWithValue("$t", (amount >= 0.0) ? "Deposit" : "Withdrawal");
			sqliteCommand.Parameters.AddWithValue("$v", amount);
			sqliteCommand.Parameters.AddWithValue("$n", note);
			sqliteCommand.ExecuteNonQuery();
		}
		using (SqliteCommand sqliteCommand2 = sqliteConnection.CreateCommand())
		{
			sqliteCommand2.Transaction = sqliteTransaction;
			sqliteCommand2.CommandText = "UPDATE accounts SET balance=balance+$v WHERE name=$a";
			sqliteCommand2.Parameters.AddWithValue("$a", account);
			sqliteCommand2.Parameters.AddWithValue("$v", amount);
			sqliteCommand2.ExecuteNonQuery();
		}
		sqliteTransaction.Commit();
	}

	public static void ImportTrades(IEnumerable<TradeRecord> trades)
	{
		foreach (TradeRecord trade in trades)
		{
			trade.Id = 0L;
			Save(trade);
		}
	}
}
