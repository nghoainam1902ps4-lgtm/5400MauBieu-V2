using System;

namespace Models.Models.Template;

public class DocumentDeleteModel
{
	public Guid Id { get; set; }

	public string FileId { get; set; }

	public bool IsFromServer { get; set; }
}
