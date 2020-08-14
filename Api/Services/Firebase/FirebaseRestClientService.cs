using Api.Configuration;
using Api.Interfaces;
using Framework.Helpers;
using Framework.Interfaces;
using Google.Apis.Auth.OAuth2;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Api.Services.Firebase
{
	public class FirebaseRestClientService : IFirebaseRestClientService
	{
		private ITokenAccess Credential { get; set; }
		private ApiConfiguration ApiConfiguration { get; set; }
		private IHttpRequestService HttpRequestService { get; set; }
		private ILogger<FirebaseRestClientService> Logger { get; set; }
		private string RequestsArchiveTemplatePath { get; set; }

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

			this.RequestsArchiveTemplatePath = contentRootPath + "\\RequestsArcvives\\{0}\\{1}.txt";

		}

		public async Task ClearBasicServiceRequests<T>() where T : IRequestModel
		{
			try
			{
				string accessToken = await this.Credential.GetAccessTokenForRequestAsync();

				string operationResult = await this.HttpRequestService.GetAsync(Utils.GetFirebaseCollectionPath<T>(accessToken));

				Dictionary<string, T> entriesDictionary = operationResult != null ? JsonConvert.DeserializeObject<Dictionary<string, T>>(operationResult) : null;

				if (entriesDictionary == null || entriesDictionary?.Count() == 0)
				{
					this.Logger.LogInformation($"{nameof(ClearBasicServiceRequests)} for {typeof(T).Name} had no requests");
					return;
				}

				List<T> entries = entriesDictionary.Select(x =>
				{
					x.Value.Key = x.Key;
					return x.Value;
				}).ToList();

				//Remove all basic service requests that made two days before
				List<T> entriesForRemoval = entries.Where(m => (Utils.GetGreeceLocalDateTime() - Utils.GetDateFromUnixTimeMilliseconds(m.RequestTime)).TotalHours >= 48).ToList();

				if (entriesForRemoval.Any())
				{
					List<Task> tasks = new List<Task>();
					tasks.AddRange(entriesForRemoval.Select(modelForRemoval => { return RemoveBasicServiceRequest(modelForRemoval, accessToken); }));

					Task entriesRemovalTasks = Task.WhenAll(tasks);

					try
					{
						await entriesRemovalTasks;
					}
					catch(Exception)
					{
						entriesRemovalTasks.Exception.InnerExceptions.ToList().ForEach(e => this.Logger.LogError(e, e.Message));
					}					
				}
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
			}
		}

		private async Task RemoveBasicServiceRequest<T>(T entry, string accessToken) where T : IRequestModel
		{
			try
			{
				File.WriteAllText(string.Format(this.RequestsArchiveTemplatePath, typeof(T).Name, entry.Key), JsonConvert.SerializeObject(entry));
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, $"Unable to archive { typeof(T).Name} requests");
				return;
			}

			try
			{				
				await this.HttpRequestService.DeleteAsync(Utils.GetFirebaseCollectionItemPath(entry, accessToken));
			}
			catch(Exception ex)
			{
				this.Logger.LogError(ex,$"Unable to delete { typeof(T).Name} requests");
			}
		}

		public async Task<bool> UpdateCollectionItem(string collectionUrlPath,string jsonPatch)
		{
			try
			{
				string accessToken = await this.Credential.GetAccessTokenForRequestAsync();

				bool operationResult = await this.HttpRequestService.PatchAsync(collectionUrlPath, jsonPatch, accessToken);

				return operationResult;
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				return false;
			}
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
