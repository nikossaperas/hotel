using Api.Interfaces;
using Framework.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Threading;

namespace Api.Services.InMemoryCache
{
	public class MealMenuCache : IInMemoryCache<Framework.Models.MealMenu>
	{
		private static string MealMenuKey = "MealMenuKey";
		private ILogger<MealMenuCache> Logger { get; set; }
		private readonly IMemoryCache MemoryCache;
		
		public MealMenuCache(ILogger<MealMenuCache> logger)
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

		public void Set(Framework.Models.MealMenu cachedObject)
		{
			try
			{
				MemoryCacheEntryOptions cacheEntryOptions = new MemoryCacheEntryOptions()
				.SetAbsoluteExpiration(Timeout.InfiniteTimeSpan)
				.SetPriority(CacheItemPriority.Normal);

				this.MemoryCache.Set(MealMenuKey, cachedObject, cacheEntryOptions);
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
			}
		}

		public Framework.Models.MealMenu Get()
		{
			try
			{
				return this.MemoryCache.Get(MealMenuKey) as MealMenu;			
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				return null;
			}
		}
	}
}
