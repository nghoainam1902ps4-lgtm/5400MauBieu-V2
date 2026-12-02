using System;
using System.Collections.Generic;
using Models.Interfaces.Client;

namespace Models.Models.Client;

public class ImportInAppAssetCategoryListItemModel : IImportAttributeModel
{
	public bool IsSelected { get; set; }

	public bool IsNotImport { get; set; }

	public Guid Id { get; set; }

	public string Code { get; set; }

	public string Title { get; set; }

	public int DataType { get; set; }

	public List<ImportInAppAssetAttributeModel> AssetAttributes { get; set; }
}
