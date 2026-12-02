using System;

namespace Models.Models.Main;

public class QueryUpdateAssetOptionModel
{
	public int QueryType { get; set; }

	public Guid? ClientId { get; set; }

	public Guid? AssetCategoryId { get; set; }
}
