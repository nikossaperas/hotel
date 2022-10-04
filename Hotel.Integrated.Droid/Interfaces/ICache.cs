using System;
using System.Collections.Generic;

namespace Hotel.Integrated.Droid.Interfaces
{
	public interface ICache
	{
		public string Get(string key);
		public void Set(string key, string value, TimeSpan expireIn);
		public void Clear(string key);
		public IEnumerable<string> GetAllKeys();
		void SetInFileCache(string key, string value, TimeSpan expireIn);
		void SetInMemoryCache(string key, string value, TimeSpan expireIn);
	}
}