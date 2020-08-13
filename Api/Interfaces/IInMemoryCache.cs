namespace Api.Interfaces
{
	public interface IInMemoryCache<T> where T : class
	{
		T TryGet();
		void Set(T cachedObject);
		void Compact(double percentage);
	}
}
