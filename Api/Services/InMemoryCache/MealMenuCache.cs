using Api.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Caching.Memory;
using System;

namespace Api.Services.InMemoryCache
{
    public class MealMenuCache : MultitenantCacheBase, IInMemoryCache<Framework.Models.MealMenu>
    {
        private static string MealMenuKey = "MealMenuKey";
        private ILogger<MealMenuCache> Logger { get; set; }
        private IMemoryCache MemoryCache { get; set; }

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
                        .SetPriority(CacheItemPriority.NeverRemove)
                        .SetAbsoluteExpiration(TimeSpan.FromDays(365));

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
                return this.MemoryCache.Get(MealMenuKey) as Framework.Models.MealMenu;
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                return null;
            }
        }

        public Framework.Models.MealMenu Get(string key)
        {
            throw new NotImplementedException();
        }

        public void Set(string key, Framework.Models.MealMenu cachedObject)
        {
            throw new NotImplementedException();
        }
    }
}
