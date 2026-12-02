using System;
using Models.Attributes;

namespace Models.Models.Utility;

public class LetterEditModel
{
	public Guid Id { get; set; }

	public string FileId { get; set; }

	[MustNotEmpty]
	[Display("Tên mẫu biểu")]
	public string Title { get; set; }

	[Display("Tên biểu mẫu")]
	public string FileName { get; set; }

	[Display("Hiển thị")]
	public bool Show { get; set; }

	[Display("Vị trí hiển thị")]
	public int Position { get; set; }

	public byte[] FileData { get; set; }

	[Display("Ghi chú")]
	public string Note { get; set; }
}
