using Api.Configuration;
using Api.Interfaces;
using IdGen;
using Newtonsoft.Json;

namespace Api.Services.KeyGenerator
{
	public class KeyGenerator : IKeyGenerator
	{
        public ApiConfiguration ApiConfiguration { get { return JsonConvert.DeserializeObject(ApiConfigurationJsonString) as ApiConfiguration; } }
        public string ApiConfigurationJsonString { get; set; }

        private static IdGenerator Generator { get; set; }

		public string GetUniqueId()
		{
			return Generator.CreateId().ToString().Substring(0,18);
		}

		public void Start()
		{
			if (Generator == null)
				Generator = new IdGenerator(0);
		}
	}
}
