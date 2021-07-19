using System;

namespace Hotel.Droid.Interfaces
{
	public interface ICache
	{
		public string Get(string key);
		public void Set(string key, string value, TimeSpan expireIn);
		public void Clear(string key);
	}
}