using System.Collections.Generic;

namespace Models.Models.Client.Export;

public class ClientExportModel
{
	public bool IsApcEnter { get; set; }

	public List<ClientInfoModel> Clients { get; set; }
}
