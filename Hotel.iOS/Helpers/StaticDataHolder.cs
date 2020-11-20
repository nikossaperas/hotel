using System.Collections.Generic;

namespace IlianthosHouses.Helpers
{
    public interface IStaticDataHolder
    {
        void AddStaticObject(string key, object actualobject);
        void RemoveStaticObject(string key);
        object GetStaticObject(string key);
    }

    public class StaticDataHolder : IStaticDataHolder
    {
        private Dictionary<string, object> StaticObjectsDictionary;

        public StaticDataHolder()
        {
            this.StaticObjectsDictionary = new Dictionary<string, object>();
        }

        public void AddStaticObject(string key, object actualobject)
        {
            this.StaticObjectsDictionary.Add(key, actualobject);
        }

        public void RemoveStaticObject(string key)
        {
            this.StaticObjectsDictionary.Remove(key);
        }

        public object GetStaticObject(string key)
        {
            this.StaticObjectsDictionary.TryGetValue(key, out object staticObject);
            return staticObject;
        }
    }
}
