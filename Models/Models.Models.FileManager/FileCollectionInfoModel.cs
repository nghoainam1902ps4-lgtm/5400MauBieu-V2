using System;
using System.Collections.Generic;

namespace Models.Models.FileManager;

public class FileCollectionInfoModel
{
	public Guid? Id { get; set; }

	public int Count
	{
		get
		{
			if (Files == null)
			{
				return 0;
			}
			return Files.Count;
		}
	}

	public List<FileInfoModel> Files { get; set; }
}
