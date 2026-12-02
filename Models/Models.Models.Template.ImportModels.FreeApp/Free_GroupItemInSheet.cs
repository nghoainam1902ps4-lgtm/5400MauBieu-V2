using System;
using System.Collections.Generic;

namespace Models.Models.Template.ImportModels.FreeApp;

public class Free_GroupItemInSheet
{
	public string Name { get; set; }

	public List<Free_ClientAttribute> AttributeClients { get; set; }

	public List<Free_FileInGroup> Docs { get; set; }

	public List<Free_PiiRow> ExtendAttributes { get; set; }

	public List<Free_AssetTotalItem> AssetTotalItems { get; set; }

	public string TotalPropertyName { get; set; }

	public bool IsShowListButton { get; set; }

	public bool IsShowProjectButton { get; set; }

	public bool IsHide { get; set; }

	public string AssetTitle { get; set; }

	public int AssetTypeId { get; set; }

	public DateTime? Modified { get; set; }

	public List<Free_AssetItem_Config> Assets { get; set; }
}
