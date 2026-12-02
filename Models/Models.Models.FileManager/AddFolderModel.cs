using Models.Attributes;

namespace Models.Models.FileManager;

public class AddFolderModel
{
	[MustNotEmpty]
	[MinLength(5)]
	[MaxLength(500)]
	[Display("Tên Thư Mục")]
	public string Title { get; set; }
}
