using System;
using System.Collections.Generic;

namespace Models.Models.Main.ApcFree;

public class GroupItemInSheet
{
	public string Name { get; set; }

	public List<ClientAttribute> AttributeClients { get; set; }

	public List<FileInGroup> Docs { get; set; }

	public List<PiiRow> ExtendAttributes { get; set; }

	public List<AssetTotalItem> AssetTotalItems { get; set; }

	public string TotalPropertyName { get; set; }

	public bool IsShowListButton { get; set; }

	public bool IsShowProjectButton { get; set; }

	public bool IsHide { get; set; }

	public string AssetTitle { get; set; }

	public int AssetTypeId { get; set; }

	public DateTime? Modified { get; set; }

	public List<AssetItem_Config> Assets { get; set; }

	public GroupItemInSheet()
	{
		Docs = new List<FileInGroup>();
		ExtendAttributes = new List<PiiRow>();
		AttributeClients = new List<ClientAttribute>();
		AssetTotalItems = new List<AssetTotalItem>();
	}
}
