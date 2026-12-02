using System;
using Models.Attributes;

namespace Models.Models.Template;

public class FolderCreateModel
{
	public Guid CategoryId { get; set; }

	[MustNotEmpty]
	[Display("Tên hồ sơ")]
	public string Title { get; set; }

	[Display("Hiển thị nút Danh sách?")]
	public bool IsShowAssetButton { get; set; }

	[Display("Hiển thị nút Mẫu biểu chung?")]
	public bool IsShowProjectButton { get; set; }

	[Display("Hiển thị?")]
	public bool IsShow { get; set; }

	[Display("Hiển thị ở dạng thư mục")]
	public bool IsShowCategoryType { get; set; }

	[Display("Ẩn thông tin chung?")]
	public bool IsHideBranchAttributes { get; set; }

	[Display("Ẩn thông tin hồ sơ?")]
	public bool IsHideFolderAttributes { get; set; }

	[Display("Ẩn thông tin người dùng?")]
	public bool IsHidePersonalAttributes { get; set; }

	[Display("Vị trí hiển thị")]
	public int Position { get; set; }

	public bool SkipPosition { get; set; }

	public Guid? SelectedFolderId { get; set; }

	[Display("Tạo đường phân cách trước hồ sơ")]
	public bool IsShowBreakLine { get; set; }

	public string ImgMenu { get; set; }
}
