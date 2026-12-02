using System.Collections.Generic;
using Newtonsoft.Json;

namespace Models.Models.Template;

public class TemplateGroupZipModel
{
	public string TemplateGroupName { get; set; }

	public bool IsShow { get; set; }

	public bool IsGroupZip { get; set; }

	public bool IsCategoryZip { get; set; }

	[JsonIgnore]
	public string ZipFolder { get; set; }

	public List<TemplateCategoryZipModel> TemplateCategories { get; set; }
}
