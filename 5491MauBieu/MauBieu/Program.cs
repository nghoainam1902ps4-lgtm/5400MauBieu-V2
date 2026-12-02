using System;
using System.Threading;
using System.Windows.Forms;

namespace MauBieu;

internal static class Program
{
	[STAThread]
	private static void Main(string[] args)
	{
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(defaultValue: false);
		Application.ThreadException += Application_ThreadException;
		AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
		RunMain.Run();
	}

	private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
	{
		MessageBox.Show(e.ExceptionObject.ToString());
	}

	private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
	{
		if (e.Exception.InnerException != null)
		{
			MessageBox.Show(e.Exception.InnerException.Message);
		}
		else
		{
			MessageBox.Show(e.Exception.Message);
		}
	}
}
