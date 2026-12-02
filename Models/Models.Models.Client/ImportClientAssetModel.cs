using System;
using System.Collections.Generic;

namespace Models.Models.Client;

public class ImportClientAssetModel
{
	public string Title { get; set; }

	public Guid AssetCategoryId { get; set; }

	public List<ImportClientAssetAttributeModel> AssetAttributes { get; set; }
}
