// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
using System.Windows;
using DaemonJournal.Core;
using DaemonJournal.Data;
namespace DaemonJournal;
public partial class App : Application
{
private async void Application_Startup(

object sender,
StartupEventArgs e)
{
try
{
AppPaths.Initialize();
await DatabaseInitializer.InitializeAsyn
AppState.Initialize();
var mainWindow = new MainWindow();
MainWindow = mainWindow;
mainWindow.Show();
}
catch (Exception ex)
{
MessageBox.Show(
$"Daemon Journal could not
start.\n\n{ex.Message}",
"Startup Error",
MessageBoxButton.OK,
MessageBoxImage.Error);
Shutdown();
}
}
}
