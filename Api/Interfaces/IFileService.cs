namespace Api.Interfaces
{
	public interface IFileService
	{
		void Start();
		string GetEventFileContents();
	}
}
