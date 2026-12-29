using System;
using System.Linq;
using System.Runtime.InteropServices;

namespace DaemonJournal;

internal sealed class SqliteConnection : IDisposable
{
	private nint db;

	public long LastInsertRowId => Native.sqlite3_last_insert_rowid(db);

	private string Path { get; }

	internal nint Handle => db;

	internal string Error => Marshal.PtrToStringUTF8(Native.sqlite3_errmsg(db)) ?? "SQLite error";

	public SqliteConnection(string connectionString)
	{
		string text = connectionString.Split(';').FirstOrDefault((string x) => x.StartsWith("Data Source=", StringComparison.OrdinalIgnoreCase));
		object obj;
		if (text == null)
		{
			obj = null;
		}
		else
		{
			string text2 = text;
			int num = text.IndexOf('=') + 1;
			obj = text2.Substring(num, text2.Length - num);
		}
		if (obj == null)
		{
			obj = "";
		}
		Path = (string)obj;
	}

	public void Open()
	{
		int rc = Native.sqlite3_open_v2(Path, out db, 65542, IntPtr.Zero);
		Check(rc);
	}

	public SqliteCommand CreateCommand()
	{
		return new SqliteCommand(this);
	}

	public SqliteTransaction BeginTransaction()
	{
		return new SqliteTransaction(this);
	}

	public void Execute(string sql)
	{
		nint errmsg = IntPtr.Zero;
		if (Native.sqlite3_exec(db, sql, IntPtr.Zero, IntPtr.Zero, out errmsg) != 0)
		{
			string message = ((errmsg == IntPtr.Zero) ? Error : (Marshal.PtrToStringUTF8(errmsg) ?? Error));
			if (errmsg != IntPtr.Zero)
			{
				Native.sqlite3_free(errmsg);
			}
			throw new SqliteException(message);
		}
	}

	internal void Check(int rc)
	{
		if (rc != 0)
		{
			throw new SqliteException(Error + " (SQLite code " + rc + ")");
		}
	}

	public void Dispose()
	{
		if (db != IntPtr.Zero)
		{
			Native.sqlite3_close_v2(db);
			db = IntPtr.Zero;
		}
	}
}
