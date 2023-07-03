using System;
using System.Collections.Generic;
using Api.Interfaces;
using Framework.Models;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace Api.Services.InMemoryCache
{
	public class InformationItemsCache : MultitenantCacheBase, IInMemoryCache<List<InformationItem>>
	{
		private static string MealMenuKey = "InformationItemsKey";
		private ILogger<InformationItemsCache> Logger { get; set; }
		private IMemoryCache MemoryCache { get; set; }

		public InformationItemsCache(ILogger<InformationItemsCache> logger)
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

		public void Set(List<InformationItem> cachedObject)
		{
			try
			{
				MemoryCacheEntryOptions cacheEntryOptions = new MemoryCacheEntryOptions()
					.SetPriority(CacheItemPriority.NeverRemove)
					.SetAbsoluteExpiration(TimeSpan.FromDays(365));

				this.MemoryCache.Set(MealMenuKey, cachedObject, cacheEntryOptions);
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
			}
		}

		public List<InformationItem> Get()
		{
			try
			{
				return this.MemoryCache.Get(MealMenuKey) as List<InformationItem>;
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				return null;
			}
		}

		public List<InformationItem> Get(string key)
		{
			throw new NotImplementedException();
		}

		public void Set(string key, List<InformationItem> cachedObject)
		{
			throw new NotImplementedException();
		}
	}
}
