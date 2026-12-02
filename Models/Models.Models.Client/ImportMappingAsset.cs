using System;
using System.Collections.Generic;

namespace Models.Models.Client;

public class ImportMappingAsset
{
	public string ImportAssetCategoryCode { get; set; }

	public string ImportAssetCategoryName { get; set; }

	public Guid InAppAssetCategoryId { get; set; }

	public List<ImportMappingAttribute> AssetAttributes { get; set; }
}
