using System;
using Api.Configuration;
using Api.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Threading.Tasks;
using Autofac;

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
					string mailJsonToSend = "{\"personalizations\": [{\"to\": [{\"email\": \"" + to + "\"}],\"subject\": \"" + subject + "\"}],\"from\": {\"email\": \"" + from + "\"},\"content\": [{\"type\": \"text/plain\",\"value\": \"" + body + "\"}]}";

					IHttpRequestService httpRequestService = childLifeTimeScope.Resolve<IHttpRequestService>();

					return await httpRequestService.PostAsyncWithBearerToken(this.ApiConfiguration.Settings.SendGridSettings.PostUrl,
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
	}
}
