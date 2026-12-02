using System;

namespace Models.Models.Profile;

public class ClientAssetItemBinder
{
	public Guid AssetId { get; set; }

	public Guid AssetAttributeId { get; set; }

	public Guid FolderId { get; set; }

	public Guid CategoryId { get; set; }

	public string CategoryName { get; set; }

	public string CategoryCode { get; set; }

	public string Key { get; set; }

	public string Value { get; set; }

	public string Title { get; set; }

	public int AssetOrder { get; set; }

	public bool IsSelected { get; set; }

	public string Formular { get; set; }
}
