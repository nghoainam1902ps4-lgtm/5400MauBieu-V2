using Controls.Cache;

namespace MSel;

public class BaseService
{
	public LoginInfoCache Cache { get; set; }

	public BaseService()
	{
		Cache = new LoginInfoCache();
	}
}
