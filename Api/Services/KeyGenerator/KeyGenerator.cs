using Api.Interfaces;
using IdGen;

namespace Api.Services.KeyGenerator
{
	public class KeyGenerator : IKeyGenerator
	{
		private static IdGenerator Generator { get; set; }
		
		public string GetUniqueId()
		{
			return Generator.CreateId().ToString();
		}

		public void Start()
		{
			if (Generator == null)
				Generator = new IdGenerator(0);
		}
	}
}
