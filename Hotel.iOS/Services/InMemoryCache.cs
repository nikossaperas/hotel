using Framework.Common;
using Hotel.iOS.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;

namespace Hotel.iOS.Services
{
	public class InMemoryCache : ICache
	{
		private readonly IMemoryCache _inMemoryCache;
		private List<string> _inMemoryKeys;
		private readonly ICache _decorated;

		public InMemoryCache(ICache decorated)
		{
			_inMemoryCache = new MemoryCache(new MemoryCacheOptions() { });
			_inMemoryKeys = new List<string> { Enums.CacheItem.HotelConfiguration.ToString() };
			_decorated = decorated;
		}

		public void Clear(string key)
		{
			if (_inMemoryKeys.Contains(key))
			{
				_inMemoryCache.Remove(key);
			}

			_decorated.Clear(key);
		}

		public string Get(string key)
		{
			//TODO:This is a bug! Remove the check! See the Android implementation
			if (_inMemoryKeys.Contains(key))
			{
				string value = _inMemoryCache.Get<string>(key);
				if (!string.IsNullOrEmpty(value))
					return value;

				return _decorated.Get(key);
			}

			return _decorated.Get(key);
		}

		public IEnumerable<string> GetAllKeys()
		{
			return _decorated.GetAllKeys();
		}

		public void Set(string key, string value, TimeSpan expireIn)
		{
			//TODO:This is a bug! Remove the check! See the Android implementation
			if (_inMemoryKeys.Contains(key))
			{
				_inMemoryCache.Set(key, value, expireIn);
			}

			_decorated.Set(key, value, expireIn);
		}
	}
}
