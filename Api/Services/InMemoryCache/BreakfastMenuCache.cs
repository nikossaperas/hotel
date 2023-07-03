using Api.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Caching.Memory;
using System;


namespace Api.Services.InMemoryCache
{
	public class BreakfastMenuCache: MultitenantCacheBase, IInMemoryCache<Framework.Models.BreakfastMenu>
	{
		private static string BreakfastMenuKey = "BreakfastMenuKey";
		private ILogger<BreakfastMenuCache> Logger { get; set; }
		private IMemoryCache MemoryCache { get; set; }
		
		public BreakfastMenuCache(ILogger<BreakfastMenuCache> logger)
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

		public void Set(Framework.Models.BreakfastMenu cachedObject)
		{
			try
			{
				MemoryCacheEntryOptions cacheEntryOptions = new MemoryCacheEntryOptions()
						.SetPriority(CacheItemPriority.NeverRemove)
						.SetAbsoluteExpiration(TimeSpan.FromDays(365));
			
				this.MemoryCache.Set(BreakfastMenuKey, cachedObject, cacheEntryOptions);
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
			}
		}

		public Framework.Models.BreakfastMenu Get()
		{
			try
			{
				return this.MemoryCache.Get(BreakfastMenuKey) as Framework.Models.BreakfastMenu;			
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				return null;
			}
		}
		
		public Framework.Models.BreakfastMenu Get(string key)
		{
			throw new NotImplementedException();
		}

		public void Set(string key, Framework.Models.BreakfastMenu cachedObject)
		{
			throw new NotImplementedException();
		}
	}
}
