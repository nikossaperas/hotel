using System;
using System.Collections.Generic;

namespace Hotel.iOS.Interfaces
{
	public interface ICache
	{
		string Get(string key);
		void Set(string key, string value, TimeSpan expireIn);
		void Clear(string key);
		IEnumerable<string> GetAllKeys();
	}
}
