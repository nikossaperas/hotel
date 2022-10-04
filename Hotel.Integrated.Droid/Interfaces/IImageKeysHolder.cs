using System.Collections.Generic;

namespace Hotel.Integrated.Droid.Interfaces
{
    public interface IImagesKeysHolder
    {
        void AddImageInCache(string type, string image);

        List<string> GetImagesForType(string type);

        void RemoveType(string type);

        bool IsImageInCache(string image, string type);

    }
}