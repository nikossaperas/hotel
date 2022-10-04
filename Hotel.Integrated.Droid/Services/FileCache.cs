using System;
using System.Collections.Generic;
using System.Linq;
using Hotel.Integrated.Droid.Interfaces;
using Microsoft.AppCenter.Crashes;
using MonkeyCache.FileStore;
using Xamarin.Essentials;

namespace Hotel.Integrated.Droid.Services
{
	public class FileCache : ICache
	{
		public FileCache()
		{
			Barrel.ApplicationId = AppInfo.PackageName;
		}

		public string Get(string key)
		{
			string json = string.Empty;

			try
			{
				if (!Barrel.Current.IsExpired(key))
					json = Barrel.Current.Get<string>(key);
				//Barrel returning null string hotfix
				if (json == "null")
					json = string.Empty;
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}

			return json;
		}

		public void Set(string key, string value, TimeSpan expireIn)
		{
			try
			{
				Barrel.Current.Add(key, value, expireIn);
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
		}

		public void Clear(string key)
		{
			try
			{
				IEnumerable<string> keys = GetAllKeys();

				if (keys.Contains(key))
					Barrel.Current.Empty(key);
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
		}

		public IEnumerable<string> GetAllKeys()
		{
			var keys = new List<string>();
			keys.AddRange(Barrel.Current.GetKeys(MonkeyCache.CacheState.Active));
			keys.AddRange(Barrel.Current.GetKeys(MonkeyCache.CacheState.Expired));
			keys.AddRange(Barrel.Current.GetKeys(MonkeyCache.CacheState.None));

			return keys.Distinct();
		}

		public void SetInFileCache(string key, string value, TimeSpan expireIn)
		{
			try
			{
				Barrel.Current.Add(key, value, expireIn);
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
		}

		public void SetInMemoryCache(string key, string value, TimeSpan expireIn)
		{
			
		}
	}
}