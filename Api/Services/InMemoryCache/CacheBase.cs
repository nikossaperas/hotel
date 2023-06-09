using System;
using Api.Configuration;
using Newtonsoft.Json;

namespace Api.Services.InMemoryCache
{
	public class CacheBase
	{
        public string TenantName { get; set; }
    }
}

