using System.Collections.Generic;
using Hotel.iOS.Interfaces;

namespace Hotel.iOS.Services
{
    public class StaticDataHolder : IStaticDataHolder
    {
        private Dictionary<string, object> StaticObjectsDictionary;

        public StaticDataHolder()
        {
            this.StaticObjectsDictionary = new Dictionary<string, object>();
        }

        public void AddStaticObject(string key, object actualobject)
        {
            if (this.StaticObjectsDictionary.ContainsKey(key))
                this.StaticObjectsDictionary[key] = actualobject;
            else
                this.StaticObjectsDictionary.Add(key, actualobject);
        }

        public void RemoveStaticObject(string key)
        {
            if (this.StaticObjectsDictionary.ContainsKey(key))
                this.StaticObjectsDictionary.Remove(key);
        }

        public object GetStaticObject(string key)
        {
            this.StaticObjectsDictionary.TryGetValue(key, out object staticObject);
            return staticObject;
        }
    }
}
