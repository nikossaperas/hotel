using Api.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Caching.Memory;
using System;
using Framework.Models;

namespace Api.Services.InMemoryCache
{
	public class HotelShopProductsCache : MultitenantCacheBase, IInMemoryCache<HotelShopProducts>
	{
		private static string HotelShopProductsKey = "HotelShopProductsKey";
		private ILogger<HotelShopProductsCache> Logger { get; set; }
		private IMemoryCache MemoryCache { get; set; }

		public HotelShopProductsCache(ILogger<HotelShopProductsCache> logger)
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

		public void Set(HotelShopProducts cachedObject)
		{
			try
			{
				MemoryCacheEntryOptions cacheEntryOptions = new MemoryCacheEntryOptions()
						.SetPriority(CacheItemPriority.NeverRemove)
						.SetAbsoluteExpiration(TimeSpan.FromDays(365));

				this.MemoryCache.Set(HotelShopProductsKey, cachedObject, cacheEntryOptions);
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
			}
		}

		public HotelShopProducts Get()
		{
			try
			{
				return this.MemoryCache.Get(HotelShopProductsKey) as HotelShopProducts;
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				return null;
			}
		}

		public HotelShopProducts Get(string key)
		{
			if (HotelShopProductsKey == key)
				return Get();

			return null;
		}

		public void Set(string key, HotelShopProducts cachedObject)
		{
			throw new NotImplementedException();
		}
	}
}
