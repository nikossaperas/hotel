using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IFileService
	{    
		Task Start();
		Task<string> GetEventFileContents();
	}
}
