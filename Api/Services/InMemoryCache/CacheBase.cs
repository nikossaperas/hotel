using System;
using Api.Configuration;
using Newtonsoft.Json;

namespace Api.Services.InMemoryCache
{
	public class CacheBase
	{
        public ApiConfiguration ApiConfiguration { get { return JsonConvert.DeserializeObject(ApiConfigurationJsonString) as ApiConfiguration; } }
        public string ApiConfigurationJsonString { get; set; }
    }
}

