using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IMailerService
	{
		Task<bool> Send(string subject,string body, string from, string to);
	}
}
