using System;
using System.Diagnostics;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using Controls.Forms;
using GD.Homes;
using log4net;
using Ninject;
using Ninject.Activation;
using Ninject.Parameters;
using Models.Components;
using Models.Helpers;
using Models.Interfaces.Core;
using Models.Models.Core;

namespace MauBieu;

public class RunMain
{
	public static void Run()
	{
		Application.ThreadException += Application_ThreadException;
		AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
		MauBieuIoc.Kernel = new StandardKernel();
		MauBieuIoc.Kernel.Bind<ISaveFileDialog>().To<Models.Components.SaveFileDialog>();
		MauBieuIoc.Kernel.Bind<IProcessForm>().To<ProcessForm>();
		MauBieuIoc.Kernel.Bind<ILoading>().To<Loading>();
		MauBieuIoc.Kernel.Bind<ILog>().ToMethod((IContext config) => LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType));
		FormCore.AppSetting = new AppSetting();
		FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location);
		FormCore.AppSetting.AppVersion = versionInfo.FileVersion;
		MauBieuIoc.Kernel.Bind<IAppSetting>().ToMethod((IContext config) => FormCore.AppSetting);
		GD_Homes_Main f_Main_Main = MauBieuIoc.Kernel.Get<GD_Homes_Main>(new IParameter[0]);
		f_Main_Main.Init();
		Application.Run(f_Main_Main);
	}

	private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
	{
		MessageBox.Show(e.ExceptionObject.ToString());
		MauBieuIoc.Kernel.Get<ILog>(new IParameter[0]).Error(e.ExceptionObject.ToString());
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
		MauBieuIoc.Kernel.Get<ILog>(new IParameter[0]).Error("Error", e.Exception);
	}
}
