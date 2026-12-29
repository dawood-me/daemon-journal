using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace DaemonJournal;

internal sealed class SqliteCommand : IDisposable
{
	private readonly SqliteConnection connection;

	private nint stmt;

	public string CommandText { get; set; } = "";

	public SqliteTransaction? Transaction { get; set; }

	public SqliteParameterCollection Parameters { get; } = new SqliteParameterCollection();

	public SqliteCommand(SqliteConnection c)
	{
		connection = c;
	}

	public int ExecuteNonQuery()
	{
		if (Parameters.Values.Any())
		{
			Prepare();
			while (true)
			{
				int num = Native.sqlite3_step(stmt);
				switch (num)
				{
				case 100:
					continue;
				default:
					connection.Check(num);
					break;
				case 101:
					break;
				}
				break;
			}
			Native.sqlite3_finalize(stmt);
			stmt = IntPtr.Zero;
			return Native.sqlite3_changes(connection.Handle);
		}
		connection.Execute(CommandText);
		return Native.sqlite3_changes(connection.Handle);
	}

	public object? ExecuteScalar()
	{
		Prepare();
		int num = Native.sqlite3_step(stmt);
		switch (num)
		{
		case 101:
			Native.sqlite3_finalize(stmt);
			stmt = IntPtr.Zero;
			return null;
		default:
			connection.Check(num);
			break;
		case 100:
			break;
		}
		SqliteDataReader sqliteDataReader = new SqliteDataReader(connection, stmt);
		stmt = IntPtr.Zero;
		object value = sqliteDataReader.GetValue(0);
		sqliteDataReader.Dispose();
		return value;
	}

	public SqliteDataReader ExecuteReader()
	{
		Prepare();
		SqliteDataReader result = new SqliteDataReader(connection, stmt);
		stmt = IntPtr.Zero;
		return result;
	}

	private void Prepare()
	{
		if (stmt != IntPtr.Zero)
		{
			Native.sqlite3_finalize(stmt);
			stmt = IntPtr.Zero;
		}
		int rc = Native.sqlite3_prepare_v2(connection.Handle, CommandText, -1, out stmt, IntPtr.Zero);
		connection.Check(rc);
		foreach (KeyValuePair<string, object> value4 in Parameters.Values)
		{
			int num = Native.sqlite3_bind_parameter_index(stmt, value4.Key);
			if (num != 0)
			{
				object value = value4.Value;
				int num2 = ((value != null && !(value is DBNull)) ? ((value is int num3) ? Native.sqlite3_bind_int64(stmt, num, num3) : ((value is long value2) ? Native.sqlite3_bind_int64(stmt, num, value2) : ((value is bool flag) ? Native.sqlite3_bind_int(stmt, num, flag ? 1 : 0) : ((value is float num4) ? Native.sqlite3_bind_double(stmt, num, num4) : ((!(value is double value3)) ? BindString(stmt, num, Convert.ToString(value, CultureInfo.InvariantCulture) ?? "") : Native.sqlite3_bind_double(stmt, num, value3)))))) : Native.sqlite3_bind_null(stmt, num));
				int rc2 = num2;
				connection.Check(rc2);
			}
		}
	}

	private static int BindString(nint s, int i, string value)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(value);
		return Native.sqlite3_bind_text(s, i, bytes, bytes.Length, new IntPtr(-1));
	}

	public void Dispose()
	{
		if (stmt != IntPtr.Zero)
		{
			Native.sqlite3_finalize(stmt);
			stmt = IntPtr.Zero;
		}
	}
}
