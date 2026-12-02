using System.Collections.Generic;

namespace Models.Models.Template.ImportModels.FreeApp;

public class Free_AssetItem_Config
{
	public int Id { get; set; }

	public int AssetTypeId { get; set; }

	public List<Free_PiiRow> Properties { get; set; }

	public List<Free_AssetTotalItem> AssetTotalItems { get; set; }

	public bool IsShow { get; set; }
}
