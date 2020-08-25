using System;
using Api.Configuration;
using Api.Interfaces;
using Framework.Models.Administration.ReceptionResponse;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Api.Services.InMemoryCache
{
	public class LogInCache: IInMemoryCache<ReceptionLogInResponse>
	{
		private ILogger<LogInCache> Logger { get; set; }
		private IMemoryCache MemoryCache { get; set; }
		private ApiConfiguration ApiConfiguration { get; set; }
		public LogInCache(IOptionsSnapshot<ApiConfiguration> apiConfiguration, ILogger<LogInCache> logger)
		{
			this.ApiConfiguration = apiConfiguration.Value;
			this.MemoryCache = new MemoryCache(new MemoryCacheOptions());
			this.Logger = logger;
		}

		public ReceptionLogInResponse Get()
		{
			throw new NotImplementedException();
		}

		public void Set(ReceptionLogInResponse cachedObject)
		{
			throw new NotImplementedException();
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

		public ReceptionLogInResponse Get(string key)
		{
			try
			{
				return (this.MemoryCache.Get(key) as ReceptionLogInResponse);
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				return null;
			}
		}

		public void Set(string key, ReceptionLogInResponse cachedObject)
		{
			try
			{
				MemoryCacheEntryOptions cacheEntryOptions = new MemoryCacheEntryOptions()
					.SetPriority(CacheItemPriority.Normal)
					.SetSlidingExpiration(TimeSpan.FromMinutes(this.ApiConfiguration.Settings.ApiSettings.LoginTimeoutInMinutes));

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
