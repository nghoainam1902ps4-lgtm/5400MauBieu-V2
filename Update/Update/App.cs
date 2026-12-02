using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;

namespace Update;

public class App : Application
{
	private void Application_Startup(object sender, StartupEventArgs e)
	{
		if (e.Args != null && e.Args.Length != 0)
		{
			MainWindow mainWindow = new MainWindow();
			mainWindow.FileUpdate = Uri.UnescapeDataString(e.Args[0]);
			mainWindow.Show();
		}
		else
		{
            //Process.Start("APC.exe", "/update");
            Process.Start("5491MauBieu.exe", "/update");
            Application.Current.Shutdown();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		base.Startup += Application_Startup;
	}

	[STAThread]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public static void Main()
	{
		App app = new App();
		app.InitializeComponent();
		app.Run();
	}
}
