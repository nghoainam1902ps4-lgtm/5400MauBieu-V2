using System;

namespace Models.Models.FileManager;

public class FileInfoModel
{
	public Guid? Id { get; set; }

	public string Title { get; set; }

	public string FileId { get; set; }

	public DateTime Modified { get; set; }

	public FileInfoModel Clone()
	{
		return (FileInfoModel)MemberwiseClone();
	}
}
