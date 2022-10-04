namespace Hotel.Integrated.Droid.Interfaces
{
	public interface IStaticDataHolder
	{
		void AddStaticObject(string key, object actualobject);
		void RemoveStaticObject(string key);
		object GetStaticObject(string key);
	}
}