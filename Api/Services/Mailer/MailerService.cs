using System;
using Api.Configuration;
using Api.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Threading.Tasks;
using Autofac;
using SendGrid;
using SendGrid.Helpers.Mail; 
using System.IO;

namespace Api.Services.Mailer
{
	public class MailerService : IMailerService
	{
		private ApiConfiguration ApiConfiguration { get; set; }
		private ILogger<MailerService> Logger { get; set; }
		private ILifetimeScope LifetimeScope { get; set; }

		public MailerService(IOptionsSnapshot<ApiConfiguration> applicationConfiguration,ILifetimeScope lifetimeScope, ILogger<MailerService> logger)
		{
			this.LifetimeScope = lifetimeScope;
			this.ApiConfiguration = applicationConfiguration.Value;
			this.Logger = logger;
		}

		public async Task<bool> Send(string subject, string body, string from, string to)
		{
			try
			{
				using (ILifetimeScope childLifeTimeScope = this.LifetimeScope.BeginLifetimeScope())
				{
					string mailJsonToSend = "{\"personalizations\": [{\"to\": [{\"email\": \"" + to + "\"}],\"subject\": \"" + subject + "\"}],\"from\": {\"email\": \"" + from + "\"},\"content\": [{\"type\": \"text/html\",\"value\": \"" + body + "\"}]}";

					IHttpRequestService httpRequestService = childLifeTimeScope.Resolve<IHttpRequestService>();

					return await httpRequestService.PostJsonAsyncWithBearerToken(this.ApiConfiguration.Settings.SendGridSettings.PostUrl,
						mailJsonToSend,
						authenticationBearerToken: this.ApiConfiguration.Settings.SendGridSettings.ApiKey);
				}
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex,ex.Message);
			}

			return false;
		}

		public async Task<bool> SendWithAttachements(string subject, string body, string from, string to,Tuple<string,byte[]>[] files)
		{
			try
			{
				SendGridClient sendGridClient = new SendGridClient(this.ApiConfiguration.Settings.SendGridSettings.ApiKey);
				SendGridMessage sendGridMessage = MailHelper.CreateSingleEmail(new EmailAddress(from), new EmailAddress(to), subject, body, "");

				foreach(Tuple<string,byte[]> fileTuple in files)
				{
					byte[] bytes = fileTuple.Item2;
					string file = Convert.ToBase64String(bytes);
					sendGridMessage.AddAttachment($"{fileTuple.Item1}.pdf", file);
				}

				Response response = await sendGridClient.SendEmailAsync(sendGridMessage);

				return response.IsSuccessStatusCode;
			}
			catch(Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
			}

			return false;
		}
	}
}
