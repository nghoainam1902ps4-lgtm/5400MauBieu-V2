using System;
using System.Runtime.Caching;

namespace Models.Helpers;

public class CacheManager<T> where T : class
{
	private static ObjectCache _cache = MemoryCache.Default;

	public T this[string key]
	{
		get
		{
			object obj = _cache.Get(key);
			if (obj == null)
			{
				return null;
			}
			return (T)obj;
		}
		set
		{
			if (_cache.Contains(key))
			{
				_cache.Remove(key);
			}
			_cache.Set(key, value, DateTime.Now.AddDays(1.0));
		}
	}
}
