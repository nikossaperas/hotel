using Hotel.iOS.Interfaces; 
using System.Collections.Generic;
using System.Linq;

namespace Hotel.iOS.Services
{
    public class ImagesKeysHolder : IImagesKeysHolder
    {
        public ImagesKeysHolder()
        {
             
        }

		public void AddImageInCache(string type, string image)
		{
			var key = GetImageCacheKey(type, image);
			if (string.IsNullOrEmpty(ServicesProvider.Cache.Get(key)))
			{
				ServicesProvider.Cache.Set(key, true.ToString(), System.TimeSpan.FromDays(365));
			}
		}

		public List<string> GetImagesForType(string type)
		{
			var imagesForType = ServicesProvider.Cache.GetAllKeys().Where(k => k.StartsWith($"Image_{type}")).Select(k => k.Replace($"Image_{type}", string.Empty)).ToList();
			return imagesForType;
		}

		public bool IsImageInCache(string image, string type)
		{
			var key = GetImageCacheKey(type, image);
			string valueForKey = ServicesProvider.Cache.Get(key);

			return !string.IsNullOrEmpty(valueForKey);
		}

		public void RemoveType(string type)
		{
			var keysToRemove = ServicesProvider.Cache.GetAllKeys().Where(k => k.StartsWith($"Image_{type}")).Select(k => k).ToList();

			keysToRemove.ForEach(k =>
			{
				ServicesProvider.Cache.Clear(k);
			});
		}

		public string GetImageCacheKey(string type, string key)
		{
			return $"Image_{type}_{key}";
		}
	}
}
