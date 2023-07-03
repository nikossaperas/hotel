using Api.Interfaces;
using Framework.Models.Stripe;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System;

namespace Api.Services.InMemoryCache
{
	public class StripeCache : MultitenantCacheBase, IInMemoryCache<PaymentRequest>
	{
		private ILogger<StripeCache> Logger { get; set; }
		private IMemoryCache MemoryCache { get; set; }
		
		public StripeCache(ILogger<StripeCache> logger) {
			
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

		public PaymentRequest Get()
		{
			throw new NotImplementedException();
		}

		public PaymentRequest Get(string key)
		{
			try
			{
				return (this.MemoryCache.Get(key) as PaymentRequest);
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				return null;
			}
		}

		public void Set(PaymentRequest cachedObject)
		{
			throw new NotImplementedException();
		}

		public void Set(string key, PaymentRequest cachedObject)
		{
			try
			{
				MemoryCacheEntryOptions cacheEntryOptions = new MemoryCacheEntryOptions()
					.SetPriority(CacheItemPriority.High)
					.SetAbsoluteExpiration(TimeSpan.FromMinutes(59));
				
				this.MemoryCache.Set(key, cachedObject, cacheEntryOptions);
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}
	}
}
