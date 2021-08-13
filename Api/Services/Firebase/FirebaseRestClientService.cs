using Api.Interfaces;
using Framework.Helpers;
using Framework.Interfaces;
using Google.Apis.Auth.OAuth2;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Framework.Models;
using Newtonsoft.Json.Linq;

namespace Api.Services.Firebase
{
	public class FirebaseRestClientService : IFirebaseRestClientService
	{
		private ITokenAccess Credential { get; set; }
		private IHttpRequestService HttpRequestService { get; set; }
		private ILogger<FirebaseRestClientService> Logger { get; set; }
		private string RequestsArchiveTemplatePath { get; set; }

		public FirebaseRestClientService(IWebHostEnvironment webHostEnvironment, IHttpRequestService httpRequestService, ILogger<FirebaseRestClientService> logger)
		{
			this.HttpRequestService = httpRequestService;

			string contentRootPath = webHostEnvironment.ContentRootPath;
			string pathToJson = contentRootPath + "\\Config\\FirebaseServiceAccount.json";
			string jsonContent;
			using (StreamReader stream = new StreamReader(pathToJson))
			{
				jsonContent = stream.ReadToEnd();
			}

			Credential = GoogleCredential.FromJson(jsonContent).CreateScoped(new string[]
			{"https://www.googleapis.com/auth/firebase.database",
				"https://www.googleapis.com/auth/userinfo.email" });

			this.Logger = logger;

			this.RequestsArchiveTemplatePath = contentRootPath + "\\RequestsArchives\\{0}\\{1}.txt";
		}

		public async Task ClearServiceRequests<T>() where T : IRequestModel
		{
			try
			{
				string accessToken = await this.Credential.GetAccessTokenForRequestAsync();

				string operationResult = await this.HttpRequestService.GetAsync(Utils.GetFirebaseCollectionPath<T>(), accessToken);

				Dictionary<string, T> entriesDictionary = operationResult != null ? JsonConvert.DeserializeObject<Dictionary<string, T>>(operationResult) : null;

				if (entriesDictionary == null || !entriesDictionary.Any())
				{
					this.Logger.LogInformation($"{nameof(ClearServiceRequests)} for {typeof(T).Name} had no requests");
					return;
				}

				foreach (string entriesDictionaryKey in entriesDictionary.Keys)
				{
					T value = entriesDictionary[entriesDictionaryKey];
					value.Key = entriesDictionaryKey;
				}

				List<T> entries = entriesDictionary.Select(x => x.Value).ToList();

				//Remove all service requests that made two days before
				List<T> entriesForRemoval = entries.Where(m => (Utils.GetCurrentLocalDateTime() - Utils.GetDateFromUnixTimeMilliseconds(m.RequestTime)).TotalHours >= 48).ToList();

				if (entriesForRemoval.Any())
				{
					List<Task> tasks = new List<Task>();
					tasks.AddRange(entriesForRemoval.Select(modelForRemoval => { return RemoveBasicServiceRequest(modelForRemoval); }));

					Task entriesRemovalTasks = Task.WhenAll(tasks);

					try
					{
						await entriesRemovalTasks;
					}
					catch (Exception)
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

		private async Task RemoveBasicServiceRequest<T>(T entry) where T : IRequestModel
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
				string accessToken = await this.Credential.GetAccessTokenForRequestAsync();
				await this.HttpRequestService.DeleteAsync(Utils.GetFirebaseCollectionItemPath<T>(entry.Key), accessToken);
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, $"Unable to delete { typeof(T).Name} requests");
			}
		}

		public async Task<bool> UpdateCollectionItem(string collectionUrlPath, string jsonPatch)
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

		public async Task<T> GetCollectionItem<T>(string collectionPath) where T : IRequestModel
		{
			try
			{
				string accessToken = await this.Credential.GetAccessTokenForRequestAsync();

				string resultItem = await this.HttpRequestService.GetAsync(collectionPath, accessToken);

				return JsonConvert.DeserializeObject<T>(resultItem);
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}

		public async Task<List<T>> GetCollectionItems<T>(string collectionPath) where T : IRequestModel
		{
			try
			{
				string accessToken = await this.Credential.GetAccessTokenForRequestAsync();

				string resultString = await this.HttpRequestService.GetAsync(collectionPath, accessToken);

				if (string.IsNullOrEmpty(resultString))
					return new List<T>();

				dynamic dynamicDataObjectList = JsonConvert.DeserializeObject<dynamic>(resultString);

				List<T> resultList = new List<T>();
				foreach (dynamic itemDynamic in dynamicDataObjectList)
				{
					T item = JsonConvert.DeserializeObject<T>(((JProperty)itemDynamic).Value.ToString());
					item.Key = ((JProperty)itemDynamic).Name;
					resultList.Add(item);
				}

				return resultList;
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}

		public async Task<string> CreateCollectionItem<T>(string collectionPath, string jsonString) where T : IRequestModel
		{
			try
			{
				string accessToken = await this.Credential.GetAccessTokenForRequestAsync();
				string keyObject = await this.HttpRequestService.PostAsync
				(url: collectionPath,
					jsonValue: jsonString,
					accessToken: accessToken);

				string key = JsonConvert.DeserializeObject<FirebasePostResponseObject>(keyObject).name;

				return key;
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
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

		public async Task<bool> DeleteCollection<T>() where T : IRequestModel
		{
			try
			{
				string accessToken = await this.Credential.GetAccessTokenForRequestAsync();
				await this.HttpRequestService.DeleteAsync(Utils.GetFirebaseCollectionPath<T>(), accessToken);
				return true;
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, $"Unable to delete { typeof(T).Name} Collection");
				return false;
			}
		}
	}
}
