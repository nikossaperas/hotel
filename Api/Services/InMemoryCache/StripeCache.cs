using Api.Configuration;
using Api.Interfaces;
using Framework.Models.Stripe;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;

namespace Api.Services.InMemoryCache
{
	public class StripeCache : IInMemoryCache<PaymentRequest>
	{
		private ILogger<StripeCache> Logger { get; set; }
		private IMemoryCache MemoryCache { get; set; }
		private ApiConfiguration ApiConfiguration { get; set; }
		public StripeCache(IOptionsSnapshot<ApiConfiguration> apiConfiguration, ILogger<StripeCache> logger)
		{
			this.ApiConfiguration = apiConfiguration.Value;
			this.MemoryCache = new MemoryCache(new MemoryCacheOptions());
			this.Logger = logger;
		}

		public void Compact(double percentage)
		{
			throw new NotImplementedException();
		}

		public PaymentRequest Get()
		{
			throw new NotImplementedException();
		}

		public PaymentRequest Get(string key)
		{
			throw new NotImplementedException();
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
