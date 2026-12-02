using System;
using Models.Attributes;

namespace Models.Models.Template;

public class CategoryCreateModel
{
	[MustNotEmpty]
	[Display("Tên nhóm hồ sơ")]
	public string Title { get; set; }

	[Display("Tên Menu")]
	public Guid GroupId { get; set; }

	[Display("Hiển thị")]
	public bool IsShow { get; set; }

	[Display("Vị trí hiển thị")]
	public int Position { get; set; }

	public bool SkipPoisition { get; set; }

	[Display("Tạo đường phân cách trước nhóm hồ sơ")]
	public bool IsShowBreakLine { get; set; }

	public string ImgMenu { get; set; }
}
