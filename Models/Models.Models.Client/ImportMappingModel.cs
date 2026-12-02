using System.Collections.Generic;
using Models.Enums;

namespace Models.Models.Client;

public class ImportMappingModel
{
	public bool IsCheckClientId { get; set; }

	public ImportFileType FileType { get; set; }

	public int ClientCount { get; set; }

	public List<ImportMappingAttribute> ClientInfoProperties { get; set; }

	public List<ImportMappingAsset> MappingAssets { get; set; }
}
