using Api.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Caching.Memory;
using System;
using Framework.Models;
namespace Api.Services.InMemoryCache
{
	public class BarProductsCache : MultitenantCacheBase, IInMemoryCache<BarProducts>
	{
		private static string BarProductsKey = "BarProductsKey";
		private ILogger<BarProductsCache> Logger { get; set; }
		private IMemoryCache MemoryCache { get; set; }

		public BarProductsCache(ILogger<BarProductsCache> logger)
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

		public void Set(BarProducts cachedObject)
		{
			try
			{
				MemoryCacheEntryOptions cacheEntryOptions = new MemoryCacheEntryOptions()
						.SetPriority(CacheItemPriority.NeverRemove)
				        .SetAbsoluteExpiration(TimeSpan.FromDays(365));

				this.MemoryCache.Set(BarProductsKey, cachedObject, cacheEntryOptions);
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
			}
		}

		public BarProducts Get()
		{
			try
			{
				return this.MemoryCache.Get(BarProductsKey) as BarProducts;
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				return null;
			}
		}

		public BarProducts Get(string key)
		{
			if (BarProductsKey == key)
				return Get();

			return null;
		}

		public void Set(string key, BarProducts cachedObject)
		{
			throw new NotImplementedException();
		}
	}
}
