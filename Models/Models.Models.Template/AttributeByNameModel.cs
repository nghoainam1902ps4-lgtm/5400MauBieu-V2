using System;

namespace Models.Models.Template;

public class AttributeByNameModel
{
	public Guid Id { get; set; }

	public string GroupTitle { get; set; }

	public string CategoryTitle { get; set; }

	public string FolderTitle { get; set; }

	public string PropTitle { get; set; }

	public int DataType { get; set; }

	public string Formular { get; set; }
}
