using System;
using System.Collections.Generic;

namespace Models.Models.Client.Export;

public class ImportRowAssetCategoryInfo
{
	public string ImportAssetCategoryCode { get; set; }

	public string ImportAssetCategoryName { get; set; }

	public Guid InAppAssetCategoryId { get; set; }

	public string InAppAssetCategoryName { get; set; }

	public string[] ImportAssetNames { get; set; }

	public List<ImportRowAssetInfo> ImportAssetAttributes { get; set; }
}
