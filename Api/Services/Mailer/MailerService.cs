using Api.Configuration;
using Api.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Threading.Tasks;

namespace Api.Services.Mailer
{
	public class MailerService : IMailerService
	{
		private ApiConfiguration ApiConfiguration { get; set; }
		private ILogger<MailerService> Logger { get; set; }
		private static string Mail = "{\"personalizations\": [{\"to\": [{\"email\": \"{0}\"}],\"subject\": \"{1}\"}],\"from\": {\"email\": \"{2}\"},\"content\": [{\"type\": \"text/plain\",\"value\": \"" + "{3}" + "\"}]}";  

		public MailerService(IOptionsSnapshot<ApiConfiguration> applicationConfiguration, ILogger<MailerService> logger)
		{
			this.ApiConfiguration = applicationConfiguration.Value;
			this.Logger = logger;
		}

		public Task<bool> Send(string subject, string body, string from, string to)
		{
			string mailToSend = string.Format(Mail,to,subject,from,body);

			throw new NotImplementedException();
		}
	}
}
