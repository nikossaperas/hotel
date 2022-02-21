using Hotel.iOS.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;

namespace Hotel.iOS.Services
{
    public class InMemoryCache : ICache
    {
        private readonly IMemoryCache _inMemoryCache;
        private readonly ICache _decorated;

        public InMemoryCache(ICache decorated)
        {
            _inMemoryCache = new MemoryCache(new MemoryCacheOptions() { });
            _decorated = decorated;
        }

        public void Clear(string key)
        {
            _inMemoryCache.Remove(key);
            _decorated.Clear(key);
        }

        public string Get(string key)
        {
            string value = _inMemoryCache.Get<string>(key);
            if (!string.IsNullOrEmpty(value))
                return value;

            return _decorated.Get(key);
        }

        public IEnumerable<string> GetAllKeys()
        {
            return _decorated.GetAllKeys();
        }

        public void Set(string key, string value, TimeSpan expireIn)
        {
            _inMemoryCache.Set(key, value, expireIn);
            _decorated.Set(key, value, expireIn);
        }

        public void SetInMemoryCache(string key, string value, TimeSpan expireIn)
        {
            _inMemoryCache.Set(key, value, expireIn);
        }

        public void SetInFileCache(string key, string value, TimeSpan expireIn)
        {
            _decorated.Set(key, value, expireIn);
        }
    }
}
