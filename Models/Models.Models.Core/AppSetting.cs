using System.Collections.Generic;
using Models.Enums;
using Models.Interfaces.Core;

namespace Models.Models.Core;

public class AppSetting : IAppSetting
{
	public string ServerUrl { get; set; }

	public string UserName { get; set; }

	public string AppVersion { get; set; }

	public string AppTitle { get; set; }

	public string LinkUpdate { get; set; }

	public int SiteId { get; set; }

	public AppMode AppMode { get; set; }

	public int TimeUpdate { get; set; }

	public float ProfileFontSize { get; set; }

	public bool IsShowTab { get; set; }

	public bool CheckUpdateInternal { get; set; }

	public bool ShowAgreementForm { get; set; }

	public int CheckUpdateTimer { get; set; }

	public bool IsDirectPrint { get; set; }

	public List<PrinterConfigModel> PrinterConfig { get; set; }

	public AppSetting()
	{
		if (string.IsNullOrEmpty(AppVersion))
		{
			Upgrade();
		}
	}

	public void Save()
	{
	}

	public void Upgrade()
	{
	}
}
