using System;
using System.Collections.Generic;

namespace DaemonJournal;

internal sealed class SqliteParameterCollection
{
	private readonly Dictionary<string, object?> values = new Dictionary<string, object>(StringComparer.Ordinal);

	internal IEnumerable<KeyValuePair<string, object?>> Values => values;

	public void AddWithValue(string name, object? value)
	{
		values[name] = value;
	}
}
