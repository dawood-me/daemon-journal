using System;
using System.Runtime.InteropServices;
using System.Text;

namespace DaemonJournal;

internal sealed class SqliteDataReader(SqliteConnection connection, nint statement) : IDisposable
{
	private bool closed;

	private bool positioned;

	public bool Read()
	{
		int num = Native.sqlite3_step(statement);
		switch (num)
		{
		case 100:
			positioned = true;
			return true;
		case 101:
			positioned = false;
			return false;
		default:
			connection.Check(num);
			return false;
		}
	}

	public bool IsDBNull(int i)
	{
		return Native.sqlite3_column_type(statement, i) == 5;
	}

	public string GetString(int i)
	{
		nint num = Native.sqlite3_column_text(statement, i);
		int num2 = Native.sqlite3_column_bytes(statement, i);
		if (num == IntPtr.Zero || num2 == 0)
		{
			return "";
		}
		byte[] array = new byte[num2];
		Marshal.Copy(num, array, 0, num2);
		return Encoding.UTF8.GetString(array);
	}

	public long GetInt64(int i)
	{
		return Native.sqlite3_column_int64(statement, i);
	}

	public double GetDouble(int i)
	{
		return Native.sqlite3_column_double(statement, i);
	}

	public object GetValue(int i)
	{
		return Native.sqlite3_column_type(statement, i) switch
		{
			1 => GetInt64(i), 
			2 => GetDouble(i), 
			3 => GetString(i), 
			4 => Array.Empty<byte>(), 
			_ => DBNull.Value, 
		};
	}

	public void Dispose()
	{
		if (!closed)
		{
			Native.sqlite3_finalize(statement);
			closed = true;
		}
	}
}
