using Models.Attributes;

namespace Models.Models.Template;

public class ModuleCreateModel
{
	[MustNotEmpty]
	[Display("Tên Menu")]
	public string Title { get; set; }

	[Display("Hiển thị")]
	public bool IsShow { get; set; }

	[Display("Vị trí hiển thị")]
	public int Position { get; set; }

	public bool SkipPosition { get; set; }
	public string ImgMenu { get; set; }
}
