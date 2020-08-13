namespace Api.Interfaces
{
	public interface IInMemoryCache<T> where T : class
	{
		T Get();
		void Set(T cachedObject);
		void Compact(double percentage);
	}
}
