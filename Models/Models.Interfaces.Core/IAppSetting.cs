using System.Collections.Generic;
using Models.Enums;
using Models.Models.Core;

namespace Models.Interfaces.Core;

public interface IAppSetting
{
	string ServerUrl { get; set; }

	string UserName { get; set; }

	string AppVersion { get; set; }

	string LinkUpdate { get; set; }

	int TimeUpdate { get; set; }

	int SiteId { get; set; }

	float ProfileFontSize { get; set; }

	AppMode AppMode { get; set; }

	bool IsShowTab { get; set; }

	bool CheckUpdateInternal { get; set; }

	bool ShowAgreementForm { get; set; }

	int CheckUpdateTimer { get; set; }

	bool IsDirectPrint { get; set; }

	List<PrinterConfigModel> PrinterConfig { get; set; }

	void Save();
}
