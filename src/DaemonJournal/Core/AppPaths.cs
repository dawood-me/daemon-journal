// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
using System.IO;
namespace DaemonJournal.Core;
public static class AppPaths
{
public static string ApplicationDirectory { get;
}
= string.Empty;
public static string DatabaseDirectory { get; pr
= string.Empty;
public static string DatabasePath { get; private
= string.Empty;
public static string ExportDirectory { get; priv
= string.Empty;
public static string BackupDirectory { get; priv
= string.Empty;
public static string ConfigDirectory { get; priv
= string.Empty;
public static void Initialize()
{
string localAppData =
Environment.GetFolderPath(
Environment.SpecialFolder.LocalAppli
ApplicationDirectory = Path.Combine(
localAppData,
AppConstants.ApplicationName);
DatabaseDirectory = ApplicationDirectory;
DatabasePath = Path.Combine(
DatabaseDirectory,
AppConstants.DatabaseFileName);
ExportDirectory = Path.Combine(
ApplicationDirectory,
"Exports");
BackupDirectory = Path.Combine(
ApplicationDirectory,
"Backups");
ConfigDirectory = Path.Combine(
ApplicationDirectory,

"Config");
Directory.CreateDirectory(ApplicationDirecto
Directory.CreateDirectory(DatabaseDirectory)
Directory.CreateDirectory(ExportDirectory);
Directory.CreateDirectory(BackupDirectory);
Directory.CreateDirectory(ConfigDirectory);
}
}
