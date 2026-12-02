using System;

namespace Models.Models.Client.Replace;

public class ClientAssetAttributeReplace
{
	public Guid AssetCategoryId { get; set; }

	public Guid FolderId { get; set; }

	public string Module { get; set; }

	public string AssetType { get; set; }

	public string FolderName { get; set; }

	public Guid AssetAttributeId { get; set; }

	public string CategoryName { get; set; }

	public int DataType { get; set; }

	public string Formular { get; set; }
}
