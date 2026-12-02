using System;
using Models.Attributes;

namespace Models.Models.Info;

public class InfoRefBranchEditModel
{
	public Guid Id { get; set; }

	[MustNotEmpty]
	[Display("Tên dữ liệu")]
	public string Title { get; set; }

	[Display("Công thức")]
	public string Value { get; set; }

	[Display("Note")]
	public string Note { get; set; }

	[Display("Vị trí hiển thị")]
	public int Position { get; set; }

	public string SelectedValue { get; set; }

	public Guid? AttrReference { get; set; }

	public bool IsAllowEditInProfile { get; set; }
}
