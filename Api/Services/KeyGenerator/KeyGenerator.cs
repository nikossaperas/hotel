using Api.Interfaces;
using IdGen;

namespace Api.Services.KeyGenerator
{
	public class KeyGenerator : IKeyGenerator
	{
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
