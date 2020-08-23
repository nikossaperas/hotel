namespace Api.Interfaces
{
	public interface IInMemoryCache<T> where T : class
	{
		T Get();
		T Get(string key);
		void Set(T cachedObject);
		void Set(string key,T cachedObject);
		void Compact(double percentage);
	}
}
