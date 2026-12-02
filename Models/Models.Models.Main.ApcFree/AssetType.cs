using System;

namespace Models.Models.Main.ApcFree;

public class AssetType
{
	public int Id { get; set; }

	public string Title { get; set; }

	public string Code { get; set; }

	public Guid AssetCategoryId { get; set; }
}
