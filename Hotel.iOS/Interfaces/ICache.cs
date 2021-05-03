using System;
namespace Hotel.iOS.Interfaces
{
	public interface ICache
	{
		string Get(string key);
		void Set(string key, string value, TimeSpan expireIn);
	}
}
