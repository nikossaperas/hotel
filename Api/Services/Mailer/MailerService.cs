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

		private static string MailJson = "{\"personalizations\": [{\"to\": [{\"email\": \"{0}\"}],\"subject\": \"{1}\"}],\"from\": {\"email\": \"{2}\"},\"content\": [{\"type\": \"text/plain\",\"value\": \"" + "{3}" + "\"}]}";  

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
				using (var childLifeTimeScope = this.LifetimeScope.BeginLifetimeScope())
				{
					string mailJsonToSend = string.Format(MailJson, to, subject, from, body);

					IHttpRequestService httpRequestService = childLifeTimeScope.Resolve<IHttpRequestService>();

					return await httpRequestService.PostAsync(this.ApiConfiguration.Settings.SendGridSettings.PostUrl,
						mailJsonToSend,
						this.ApiConfiguration.Settings.SendGridSettings.ApiKey);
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
