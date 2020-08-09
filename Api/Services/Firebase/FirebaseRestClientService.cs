using Api.Configuration;
using Api.Services.HttpRequest;
using Google.Apis.Auth.OAuth2;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Api.Services.Firebase
{
	public interface IFirebaseRestClientService
	{
		Task<bool> EmptyCollection(string collectionUrlPath);
	}

	public class FirebaseRestClientService : IFirebaseRestClientService
	{
		private ITokenAccess Credential { get; set; }
		private ApiConfiguration ApiConfiguration { get; set; }
		private IHttpRequestService HttpRequestService { get; set; }
		private ILogger<FirebaseRestClientService> Logger { get; set; }

		public FirebaseRestClientService(IWebHostEnvironment webHostEnvironment, IHttpRequestService httpRequestService, IOptionsSnapshot<ApiConfiguration> applicationConfiguration, ILogger<FirebaseRestClientService> logger)
		{
			this.ApiConfiguration = applicationConfiguration.Value;
			this.HttpRequestService = httpRequestService;

			string contentRootPath = webHostEnvironment.ContentRootPath;
			string pathtojson = contentRootPath + "\\Config\\FirebaseServiceAccount.json";
			string jsonContent = string.Empty;
			using (var stream = new StreamReader(pathtojson))
			{
				jsonContent = stream.ReadToEnd();
			}

			GoogleCredential credential = GoogleCredential.FromJson(jsonContent).CreateScoped(new string[]
			{"https://www.googleapis.com/auth/firebase.database",
				"https://www.googleapis.com/auth/userinfo.email" });

			Credential = credential as ITokenAccess;

			this.Logger = logger;
		}

		public async Task<bool> EmptyCollection(string collectionUrlPath)
		{
			try
			{
				string accessToken = await this.Credential.GetAccessTokenForRequestAsync();

				string jsonpatchPart = "{\"Value\":-1 }";

				bool operationResult = await this.HttpRequestService.PatchAsync(collectionUrlPath, jsonpatchPart, accessToken);

				return operationResult;
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				return false;
			}
		}
	}
}
