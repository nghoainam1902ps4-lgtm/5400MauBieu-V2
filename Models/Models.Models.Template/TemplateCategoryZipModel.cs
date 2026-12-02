using System.Collections.Generic;

namespace Models.Models.Template;

public class TemplateCategoryZipModel
{
	public int Index { get; set; }

	public string TemplateCategoryName { get; set; }

	public bool IsShow { get; set; }

	public bool IsShowBreakLine { get; set; }

	public List<TemplateFolderZipModel> TemplateFolders { get; set; }
}
