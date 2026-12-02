using System;
using System.Collections.Generic;

namespace Models.Models.Client;

public class ImportClientItemModel
{
	public Guid? ClientId { get; set; }

	public List<ImportClientAssetModel> Assets { get; set; }

	public List<ImportClientAttributeValueModel> AttributeValues { get; set; }
}
