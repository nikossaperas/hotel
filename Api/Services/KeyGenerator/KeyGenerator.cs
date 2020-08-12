using Api.Interfaces;
using IdGen;

namespace Api.Services.KeyGenerator
{
	public class KeyGenerator : IKeyGenerator
	{
		private static IdGenerator _generator;
		public KeyGenerator()
		{

		}

		public string GetUniqueId()
		{
			return _generator.CreateId().ToString();
		}

		public void Start()
		{
			if (_generator == null)
				_generator = new IdGenerator(0);
		}
	}
}
