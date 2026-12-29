using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;

namespace DaemonJournal;

public class App : Application
{
	private bool _contentLoaded;

	protected override void OnStartup(StartupEventArgs e)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			JournalStore.Initialize();
		}
		catch (Exception ex)
		{
			MessageBox.Show("Daemon Journal could not open its local database.\n\n" + ex.Message, "Database error", (MessageBoxButton)0, (MessageBoxImage)16);
			((Application)this).Shutdown(1);
			return;
		}
		((Application)this).OnStartup(e);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "8.0.33.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			((Application)this).StartupUri = new Uri("MainWindow.xaml", UriKind.Relative);
			Uri uri = new Uri("/DaemonJournal;component/app.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[STAThread]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "8.0.33.0")]
	public static void Main()
	{
		App app = new App();
		app.InitializeComponent();
		((Application)app).Run();
	}
}
