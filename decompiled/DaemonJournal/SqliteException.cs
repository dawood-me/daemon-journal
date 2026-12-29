using System;

namespace DaemonJournal;

internal sealed class SqliteException : Exception
{
	public SqliteException(string message)
		: base(message)
	{
	}
}
