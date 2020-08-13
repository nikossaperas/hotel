using Api.Configuration;
using Api.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Threading.Tasks;

namespace Api.Services.Mailer
{
	public class MailerService : IMailerService
	{
		private ApiConfiguration ApiConfiguration { get; set; }
		private ILogger<MailerService> Logger { get; set; }
		private IHttpRequestService HttpRequestService { get; set; }

		private static string MailJson = "{\"personalizations\": [{\"to\": [{\"email\": \"{0}\"}],\"subject\": \"{1}\"}],\"from\": {\"email\": \"{2}\"},\"content\": [{\"type\": \"text/plain\",\"value\": \"" + "{3}" + "\"}]}";  

		public MailerService(IOptionsSnapshot<ApiConfiguration> applicationConfiguration,IHttpRequestService httpRequestService, ILogger<MailerService> logger)
		{
			this.HttpRequestService = httpRequestService;
			this.ApiConfiguration = applicationConfiguration.Value;
			this.Logger = logger;
		}

		public async Task<bool> Send(string subject, string body, string from, string to)
		{
			string mailJsonToSend = string.Format(MailJson, to,subject,from,body);

			return await this.HttpRequestService.PostAsync(this.ApiConfiguration.Settings.SendGridSettings.PostUrl, mailJsonToSend,this.ApiConfiguration.Settings.SendGridSettings.APIKey);
		}
	}
}
