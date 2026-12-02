using System.Collections.Generic;

namespace Models.Models.Template.ImportModels.FreeApp;

public class Free_ExportGroupModel
{
	public Free_GroupItemInSheet Group { get; set; }

	public List<Free_AssetType> AssetTypes { get; set; }
}
