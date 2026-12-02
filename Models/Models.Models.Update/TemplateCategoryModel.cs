using System;
using System.Collections.Generic;

namespace Models.Models.Update;

public class TemplateCategoryModel
{
	public Guid Id { get; set; }

	public Guid GroupId { get; set; }

	public string Title { get; set; }

	public int Position { get; set; }

	public bool IsShow { get; set; }

	public bool IsShowBreakLine { get; set; }

	public List<TemplateFolderModel> TemplateFolders { get; set; }
}
