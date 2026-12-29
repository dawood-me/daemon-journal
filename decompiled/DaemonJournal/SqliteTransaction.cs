using System;

namespace DaemonJournal;

internal sealed class SqliteTransaction(SqliteConnection connection) : IDisposable
{
	private bool done;

	public void Commit()
	{
		if (!done)
		{
			connection.Execute("COMMIT");
			done = true;
		}
	}

	public void Dispose()
	{
		if (!done)
		{
			try
			{
				connection.Execute("ROLLBACK");
			}
			catch
			{
			}
			done = true;
		}
	}
}
