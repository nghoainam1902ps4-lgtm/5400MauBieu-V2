using System;
using System.ComponentModel;
using Models.Attributes;

namespace Models.Models.Main;

public class CleanFileModel
{
	[Display("Chọn")]
	public bool Checked { get; set; } = true;

	[Display("Kiểu")]
	public CleanType ObjectType { get; set; }

	[Display("Tên file")]
	public string FileName { get; set; }

	[Browsable(false)]
	[Display("Đường dẫn")]
	public string FullPath { get; set; }

	[Browsable(false)]
	[Display("Ngày tạo")]
	public DateTime CreateDate { get; set; }
}
