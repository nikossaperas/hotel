using System;
using System.Collections.Generic;

namespace Hotel.iOS.Interfaces
{
    public interface IImagesKeysHolder
    {
        void AddImageInCache(string type, string key);

        List<string> GetImagesForType(string type);

        void RemoveType(string type);

        bool IsImageInCache(string name, string type);

    }
}
