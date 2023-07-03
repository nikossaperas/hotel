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
using Autofac.Features.Indexed;
using Framework.Common;
using Framework.Interfaces;
using Autofac.Multitenant;

namespace Api.Services.Mailer
{
    public class MailerService : MultitenantServiceBase, IMailerService
    {
        private MultitenantContainer MultitenantContainer { get;set;}
        private ILogger<MailerService> Logger { get; set; }
        
        public MailerService(MultitenantContainer multitenantContainer, ILogger<MailerService> logger, IIndex<Enums.Hotel, IConstants> constantsIndex, IIndex<Enums.Hotel, IUrls> urlsIndex, IIndex<Enums.Hotel, ISettings> settingsIndex) : base(constantsIndex, urlsIndex, settingsIndex)
        {
            this.MultitenantContainer = multitenantContainer;
            this.Logger = logger;
        }

        public async Task<bool> Send(string subject, string body, string from, string to)
        {
            try
            {
                using (ILifetimeScope childLifeTimeScope = this.MultitenantContainer.GetTenantScope(TenantName).BeginLifetimeScope())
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
                this.Logger.LogError(ex, ex.Message);
            }

            return false;
        }

        public async Task<bool> SendWithAttachements(string subject, string body, string from, string to, Tuple<string, byte[]>[] files)
        {
            try
            {
                SendGridClient sendGridClient = new SendGridClient(this.ApiConfiguration.Settings.SendGridSettings.ApiKey);
                SendGridMessage sendGridMessage = MailHelper.CreateSingleEmail(new EmailAddress(from), new EmailAddress(to), subject, body, "");

                foreach (Tuple<string, byte[]> fileTuple in files)
                {
                    byte[] bytes = fileTuple.Item2;
                    string file = Convert.ToBase64String(bytes);
                    sendGridMessage.AddAttachment($"{fileTuple.Item1}.pdf", file);
                }

                Response response = await sendGridClient.SendEmailAsync(sendGridMessage);

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
            }

            return false;
        }

        public string GetAdministratorEmail()
        {
            return this.ApiConfiguration.Settings.ApiSettings.AdministratorEmail;
        }
    }
}
