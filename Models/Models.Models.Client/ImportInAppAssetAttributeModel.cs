using System;
using Models.Interfaces.Client;

namespace Models.Models.Client;

public class ImportInAppAssetAttributeModel : IImportAttributeModel
{
	public bool IsSelected { get; set; }

	public bool IsNotImport { get; set; }

	public Guid Id { get; set; }

	public string Title { get; set; }

	public int DataType { get; set; }
}
