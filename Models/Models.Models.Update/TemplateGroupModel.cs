using System;
using System.Collections.Generic;

namespace Models.Models.Update;

public class TemplateGroupModel
{
	public Guid Id { get; set; }

	public string Code { get; set; }

	public string Title { get; set; }

	public int Position { get; set; }

	public string Permission { get; set; }

	public List<TemplateCategoryModel> TemplateCategories { get; set; }
}
