using System;
using System.Collections.Generic;

namespace Models.Models.Update;

public class TemplateAssetCategoryModel
{
	public Guid Id { get; set; }

	public string Code { get; set; }

	public string Title { get; set; }

	public int Position { get; set; }

	public List<TemplateAssetAttributeModel> TemplateAssetAttributes { get; set; }
}
