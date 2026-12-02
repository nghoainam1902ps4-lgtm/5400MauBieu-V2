using System;
using Models.Attributes;

namespace Models.Models.FileManager;

public class UpdateFolderModel
{
	public Guid? Id { get; set; }

	[MustNotEmpty]
	[MinLength(5)]
	[MaxLength(500)]
	[Display("Tên Thư Mục")]
	public string Title { get; set; }
}
