using System.Collections.Generic;

namespace Models.Models.Client.ImportFree;

public class ImportFreeModel
{
	public int Id { get; set; }

	public List<string[]> Properties { get; set; }

	public List<ImportFreeAssetModel> PayInSlips { get; set; }
}
