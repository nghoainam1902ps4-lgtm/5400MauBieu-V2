using System;
using Models.Attributes;
using Models.Interfaces.Core;

namespace Models.Models.Template;

public class ModuleListItemModel : IListItem
{
	public Guid Id { get; set; }

	[Display("Tên Menu")]
	public string Title { get; set; }

	[Display("Hiển thị")]
	public bool Show { get; set; }

	[Display("Vị trí")]
	public int Position { get; set; }

    //public string imgmodule { get; set; }
    public string ImgMenu { get; set; }
}
