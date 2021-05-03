using System;
using Microsoft.AppCenter.Crashes;
using MonkeyCache.FileStore;
using Xamarin.Essentials;
using Hotel.iOS.Interfaces;

namespace Hotel.iOS.Services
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
	}
}
