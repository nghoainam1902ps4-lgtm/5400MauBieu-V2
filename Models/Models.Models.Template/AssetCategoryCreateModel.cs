using Models.Attributes;

namespace Models.Models.Template;

public class AssetCategoryCreateModel
{
	[MustNotEmpty]
	[Display("Loại danh sách")]
	public string Title { get; set; }

	[MustNotEmpty]
	[Display("Mã danh sách")]
	public string Code { get; set; }

	[Display("Vị trí hiển thị")]
	public int Position { get; set; }

	public bool SkipPosition { get; set; }
}
