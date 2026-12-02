using System;
using System.ComponentModel;
using Models.Attributes;
using Models.Interfaces.Core;

namespace Models.Models.Template;

public class FolderListItemModel : IListItem
{
	public Guid Id { get; set; }

	[Display("Tên hồ sơ")]
	public string Title { get; set; }

	[Display("Hiển thị nút Danh sách?")]
	public bool IsShowAssetButton { get; set; }

	[Display("Hiển thị nút Mẫu biểu khác?")]
	public bool IsShowProjectButton { get; set; }

	[Display("Ẩn thông tin chung?")]
	public bool? IsShowBranchButton { get; set; }

	[Display("Ẩn thông tin hồ sơ?")]
	public bool? IsShowFolderButton { get; set; }

	[Display("Ẩn thông tin người dùng?")]
	public bool? IsShowPersonalButton { get; set; }

	[Display("Hiển thị")]
	public bool Show { get; set; }

	[Display("Vị trí")]
	public int Position { get; set; }

	[Browsable(false)]
	public bool IsShowBreakLine { get; set; }

	[Browsable(false)]
	public bool IsShowCategoryType { get; set; }
	public string ImgMenu { get; set; }
}
