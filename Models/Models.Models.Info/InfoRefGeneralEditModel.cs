using System;
using Models.Attributes;

namespace Models.Models.Info;

public class InfoRefGeneralEditModel
{
	public Guid Id { get; set; }

	[MustNotEmpty]
	[Display("Tên dữ liệu")]
	public string Title { get; set; }

	[Display("Công thức")]
	public string Value { get; set; }

	[Display("Ghi chú")]
	public string Note { get; set; }

	[Display("Vị trí hiển thị")]
	public int Position { get; set; }

	[Display("Cập nhật cho tất cả người dùng")]
	public bool UpdateForAll { get; set; }

	public string SelectedValue { get; set; }
}
