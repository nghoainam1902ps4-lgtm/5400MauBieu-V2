using Models.Interfaces.Core;

namespace BUS.Homes;

public class UpdateConfig : IUpdateConfig
{
	public string FileUpdateVersion { get; set; }

	public string FileUpdateTime { get; set; }

	public string FileUpdateCustom { get; set; }
}
