using Models.Enums;
using Models.Interfaces.Core;

namespace BUS.Homes;

public class ApcModeBusiness : IApcMode
{
	public AppMode Mode { get; set; }

	public ApcModeBusiness()
	{
		Mode = AppMode.Offline;
	}
}
