using System.Collections.Generic;
using Models.Models.Core;
using Models.Models.Menu;

namespace GD.Homes;

public class AppInitInfoModel
{
	public string AppTitle { get; set; }

	public string LinkUpdate { get; set; }

	public bool? AutoUpdate { get; set; }

	public float ProfileFontSize { get; set; }

	public bool IsShowTab { get; set; }

	public bool CheckUpdateInternal { get; set; }

	public bool ShowAgreementForm { get; set; }

	public int CheckUpdateTimer { get; set; }

	public bool IsAutoPrint { get; set; }

	public List<PrinterConfigModel> PrinterConfig { get; set; }

	public List<MenuModel> Menus { get; set; }
}
