using Models.Helpers;
using User.Domains.Models;

namespace Controls.Cache;

public class LoginInfoCache
{
	private CacheManager<UserInfoModel> _cacheManager;

	public LoginInfoCache()
	{
		_cacheManager = new CacheManager<UserInfoModel>();
	}

	public UserInfoModel Get(string key)
	{
		return _cacheManager[key];
	}

	public void Set(string key, UserInfoModel obj)
	{
		_cacheManager[key] = obj;
	}
}
