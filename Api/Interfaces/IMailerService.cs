using System;
using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IMailerService
	{
		Task<bool> Send(string subject,string body, string from, string to);
		Task<bool> SendWithAttachements(string subject, string body, string from, string to, Tuple<string, byte[]>[] files);
		string GetAdministratorEmail();
    }
}
