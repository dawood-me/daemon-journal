using System.Runtime.InteropServices;

namespace DaemonJournal;

internal static class Native
{
	private const string Dll = "winsqlite3.dll";

	[DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern int sqlite3_open_v2([MarshalAs(UnmanagedType.LPUTF8Str)] string filename, out nint db, int flags, nint vfs);

	[DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern int sqlite3_close_v2(nint db);

	[DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint sqlite3_errmsg(nint db);

	[DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern int sqlite3_exec(nint db, [MarshalAs(UnmanagedType.LPUTF8Str)] string sql, nint callback, nint arg, out nint errmsg);

	[DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void sqlite3_free(nint p);

	[DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern int sqlite3_prepare_v2(nint db, [MarshalAs(UnmanagedType.LPUTF8Str)] string sql, int bytes, out nint stmt, nint tail);

	[DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern int sqlite3_step(nint stmt);

	[DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern int sqlite3_finalize(nint stmt);

	[DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern long sqlite3_last_insert_rowid(nint db);

	[DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern int sqlite3_changes(nint db);

	[DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern int sqlite3_bind_parameter_index(nint stmt, [MarshalAs(UnmanagedType.LPUTF8Str)] string name);

	[DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern int sqlite3_bind_null(nint stmt, int index);

	[DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern int sqlite3_bind_int(nint stmt, int index, int value);

	[DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern int sqlite3_bind_int64(nint stmt, int index, long value);

	[DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern int sqlite3_bind_double(nint stmt, int index, double value);

	[DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern int sqlite3_bind_text(nint stmt, int index, byte[] value, int bytes, nint destructor);

	[DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern int sqlite3_column_type(nint stmt, int index);

	[DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint sqlite3_column_text(nint stmt, int index);

	[DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern int sqlite3_column_bytes(nint stmt, int index);

	[DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern long sqlite3_column_int64(nint stmt, int index);

	[DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern double sqlite3_column_double(nint stmt, int index);
}
