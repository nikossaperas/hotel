namespace Api.Interfaces
{
	public interface IKeyGenerator
	{
		void Start();
		string GetUniqueId();
	}
}
