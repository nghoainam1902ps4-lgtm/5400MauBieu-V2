using System;
using Models.Attributes;

namespace Models.Models.Template;

public class ModuleEditModel
{
	public Guid Id { get; set; }

	[MustNotEmpty]
	[Display("Tên Menu")]
	public string Title { get; set; }

	[Display("Hiển thị")]
	public bool IsShow { get; set; }

	[Display("Vị trí hiển thị")]
	public int Position { get; set; }
	 public string ImgMenu { get; set; }
}
