using System;
using System.Collections.Generic;

namespace Models.Models.FileManager;

public class FolderModel
{
	public Guid? Id { get; set; }

	public string Title { get; set; }

	public List<FolderModel> Folders { get; set; }

	public FolderModel Clone()
	{
		return (FolderModel)MemberwiseClone();
	}
}
