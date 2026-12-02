using System.Collections.Generic;

namespace Models.Models.Menu;

public class MenuModel
{
	public string Title { get; set; }

	public string Name { get; set; }

	public string FormName { get; set; }
	 public string ImgMenu { get; set; }


    public object Tag { get; set; }

	public List<MenuModel> SubMenus { get; set; }

	public bool ShowSeparatorBefore { get; set; }

	public bool ShowSeparatorAfter { get; set; }

	public string ShortcutKeyString { get; set; }
}
