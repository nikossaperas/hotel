using System;
using Api.Interfaces;
using Framework.Models;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace Api.Services.InMemoryCache
{
    public class TabletImageCache : MultitenantCacheBase, IInMemoryCache<TabletImage>
    {
        private static string TabletsImageKey = "TabletsImageKey";
        private ILogger<TabletImageCache> Logger { get; set; }
        private IMemoryCache MemoryCache { get; set; }

        public TabletImageCache(ILogger<TabletImageCache> logger)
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

        public TabletImage Get()
        {
            throw new NotImplementedException();
        }

        public TabletImage Get(string key)
        {
            var currentObject = this.MemoryCache.Get($"{TabletsImageKey}_{key}") as TabletImage;
            return currentObject;
        }

        public void Set(TabletImage cachedObject)
        {
            throw new NotImplementedException();
        }

        public void Set(string key, TabletImage cachedObject)
        {
            try
            {
                MemoryCacheEntryOptions cacheEntryOptions = new MemoryCacheEntryOptions()
                        .SetPriority(CacheItemPriority.NeverRemove)
                        .SetSlidingExpiration(TimeSpan.FromMinutes(5));

                this.MemoryCache.Set($"{TabletsImageKey}_{key}", cachedObject, cacheEntryOptions);
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
            }
        }
    }
}

