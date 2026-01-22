using System;
using Api.Configuration;
using Api.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Threading.Tasks;
using Autofac;
using System.Text;
using System.Text.Json;

namespace Api.Services.Mailer
{
    public class MailerService : IMailerService
    {
        private ApiConfiguration ApiConfiguration { get; set; }
        private ILogger<MailerService> Logger { get; set; }
        private ILifetimeScope LifetimeScope { get; set; }

        public MailerService(IOptionsSnapshot<ApiConfiguration> applicationConfiguration, ILifetimeScope lifetimeScope,
            ILogger<MailerService> logger)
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
                    string mailjetJson = $@"
                    {{
                      ""Messages"": [
                        {{
                          ""From"": {{ ""Email"": ""{from}"" }},
                          ""To"": [ {{ ""Email"": ""{to}"" }} ],
                          ""Subject"": ""{JsonSerializer.Serialize(subject).Trim('"')}"",
                          ""HTMLPart"": ""{JsonSerializer.Serialize(body).Trim('"')}""
                        }}
                      ]
                    }}";
                    
                    IHttpRequestService httpRequestService = childLifeTimeScope.Resolve<IHttpRequestService>();

                    var authValue = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{this.ApiConfiguration.Settings.MailjetSettings.APIKey}:{this.ApiConfiguration.Settings.MailjetSettings.SECRETKey}"));
                    
                    return await httpRequestService.PostContentAsyncWithBasicAuth(this.ApiConfiguration.Settings.MailjetSettings.POSTUrl,mailjetJson,authValue);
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
                using (ILifetimeScope childLifeTimeScope = this.LifetimeScope.BeginLifetimeScope())
                {
                    var attachmentsJson = new StringBuilder();

                    for (int i = 0; i < files.Length; i++)
                    {
                        var file = files[i];

                        string base64 = Convert.ToBase64String(file.Item2);

                        attachmentsJson.Append($@"
                        {{
                            ""ContentType"": ""application/pdf"",
                            ""Filename"": ""{JsonSerializer.Serialize(file.Item1).Trim('"')}.pdf"",
                            ""Base64Content"": ""{base64}""
                        }}");

                        if (i < files.Length - 1)
                            attachmentsJson.Append(",");
                    }
                
                    string mailjetJson = $@"
                    {{
                      ""Messages"": [
                        {{
                          ""From"": {{ ""Email"": ""{JsonSerializer.Serialize(from).Trim('"')}"" }},
                          ""To"": [ {{ ""Email"": ""{JsonSerializer.Serialize(to).Trim('"')}"" }} ],
                          ""Subject"": ""{JsonSerializer.Serialize(subject).Trim('"')}"",
                          ""HTMLPart"": ""{JsonSerializer.Serialize(body).Trim('"')}"",
                          ""Attachments"": [{attachmentsJson}]
                        }}
                      ]
                    }}";
              
                    IHttpRequestService httpRequestService = childLifeTimeScope.Resolve<IHttpRequestService>();

                    var authValue = Convert.ToBase64String(
                        Encoding.ASCII.GetBytes(
                            $"{this.ApiConfiguration.Settings.MailjetSettings.APIKey}:" +
                            $"{this.ApiConfiguration.Settings.MailjetSettings.SECRETKey}"));

                    return await httpRequestService.PostContentAsyncWithBasicAuth(
                        this.ApiConfiguration.Settings.MailjetSettings.POSTUrl,
                        mailjetJson,
                        authValue);
                }
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
            }

            return false;
        }
    }
}