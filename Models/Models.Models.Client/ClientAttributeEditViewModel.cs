using System;

namespace Models.Models.Client;

public class ClientAttributeEditViewModel
{
	public Guid AttributeId { get; set; }

	public string AttributeName { get; set; }

	public Guid FolderId { get; set; }

	public string ModuleName { get; set; }

	public string GroupName { get; set; }

	public string FolderName { get; set; }

	public int DataType { get; set; }

	public string Formular { get; set; }
}
