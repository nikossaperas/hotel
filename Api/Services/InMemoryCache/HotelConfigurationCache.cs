using Api.Interfaces;
using Framework.Models;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System;

namespace Api.Services.InMemoryCache
{
	public class HotelConfigurationCache : MultitenantCacheBase, IInMemoryCache<Framework.Models.HotelConfiguration>
	{
		private static string HotelConfigurationKey = "HotelConfigurationKey";
		private ILogger<HotelConfigurationCache> Logger { get; set; }
		private IMemoryCache MemoryCache { get; set; }

		public HotelConfigurationCache(ILogger<HotelConfigurationCache> logger)
		{
			this.MemoryCache = new MemoryCache(new MemoryCacheOptions());
			this.Logger = logger;
		}

		public void Compact(double percentage)
		{
			try
			{
				((MemoryCache)this.MemoryCache).Compact(percentage);
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
			}
		}

		public HotelConfiguration Get()
		{
			try
			{
				return this.MemoryCache.Get(HotelConfigurationKey) as HotelConfiguration;			
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				return null;
			}			
		}

		public HotelConfiguration Get(string key)
		{
			throw new NotImplementedException();
		}

		public void Set(HotelConfiguration cachedObject)
		{
			try
			{
				MemoryCacheEntryOptions cacheEntryOptions = new MemoryCacheEntryOptions()
						.SetPriority(CacheItemPriority.NeverRemove)
						.SetAbsoluteExpiration(TimeSpan.FromDays(365));

				this.MemoryCache.Set(HotelConfigurationKey, cachedObject, cacheEntryOptions);
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
			}
		}

		public void Set(string key, HotelConfiguration cachedObject)
		{
			throw new NotImplementedException();
		}
	}
}
