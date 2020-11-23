using Hotel.Droid.Interfaces;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace Hotel.Droid.Services
{
    public class ImagesKeysHolder : IImagesKeysHolder
    {
        private ConcurrentDictionary<string, List<string>> ImagesTypeDictionary;

        public ImagesKeysHolder()
        {
            this.ImagesTypeDictionary = new ConcurrentDictionary<string, List<string>>();
        }

        public void AddImageInCache(string type, string imageCacheKey)
        {
            if (this.ImagesTypeDictionary.ContainsKey(type))
            {
                this.ImagesTypeDictionary.TryGetValue(type, out List<string> imageForKey);
                imageForKey?.Add(imageCacheKey);
            }
            else
            {
                this.ImagesTypeDictionary.TryAdd(type, new List<string>() { imageCacheKey });
            }
        }

        public List<string> GetImagesForType(string type)
        {
            List<string> imagesForType = new List<string>();
            if (this.ImagesTypeDictionary.ContainsKey(type))
            {
                this.ImagesTypeDictionary.TryGetValue(type, out imagesForType);
            }
            return imagesForType;
        }

        public bool IsImageInCache(string name, string type)
        {
            if (this.ImagesTypeDictionary.ContainsKey(type))
            {
                this.ImagesTypeDictionary.TryGetValue(type, out List<string> imagesForType);
                return imagesForType?.Contains(name) ?? false;
            }
            return false;
        }

        public void RemoveType(string type)
        {
            this.ImagesTypeDictionary.TryRemove(type, out List<string> _);
        }
    }
}