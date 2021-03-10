using Api.Configuration;
using Api.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Api.Services.HttpRequest
{
	public class HttpRequestService : IHttpRequestService
	{
		private HttpClient HttpClient { get; set; }
		private ApiConfiguration ApiConfiguration { get; set; }
		private ILogger<HttpRequestService> Logger { get; set; }
		private IPollyService PollyService { get; set; }

		public HttpRequestService(IPollyService pollyService, IOptionsSnapshot<ApiConfiguration> applicationConfiguration, ILogger<HttpRequestService> logger)
		{
			this.ApiConfiguration = applicationConfiguration.Value;
			this.Logger = logger;
			this.PollyService = pollyService;
			this.HttpClient = new HttpClient();
		}

		public async Task<bool> PatchAsync(string url, string jsonValue, string accessToken = null)
		{
			bool operationResult = false;

			await this.PollyService.RetryControl<Exception>(async (context) =>
			{
				HttpRequestMessage request = new HttpRequestMessage(new HttpMethod(HTTPMethod.PATCH.ToString()), accessToken == null ? url : $"{url + accessToken}");
				request.Content = new StringContent(jsonValue, Encoding.UTF8, "application/json");

				HttpResponseMessage resultsResponse = await this.HttpClient.SendAsync(request);

				if (!(resultsResponse.StatusCode == System.Net.HttpStatusCode.Accepted || resultsResponse.StatusCode == System.Net.HttpStatusCode.OK))
				{
					this.Logger.LogError($"Patch failed - invalid Status Code - Result Status Code:{resultsResponse.StatusCode}");
					operationResult = false;
				}
				else
				{
					operationResult = true;
				}

			}, this.ApiConfiguration.Settings.ApiSettings.PollyRetryCount, () =>
			{
				operationResult = false;
				return null;
			});

			return operationResult;
		}

		public async Task<string> GetAsync(string url, string accessToken = null)
		{
			string operationResult = null;

			await this.PollyService.RetryControl<Exception>(async (context) =>
			{
				string sendurl = accessToken == null ? url : url + accessToken; 

				HttpResponseMessage resultsResponse = await this.HttpClient.GetAsync(sendurl);

				if (resultsResponse.StatusCode != System.Net.HttpStatusCode.OK)
				{
					this.Logger.LogError($"Get failed - invalid Status Code - Result Status Code:{resultsResponse.StatusCode}");
				}	
				
				//Strange bug - using await sometimes fails-sometimes works - using Result to get the string content
				//operationResult = resultsResponse.Content.ReadAsStringAsync().Result;

				var stream = resultsResponse.Content.ReadAsStreamAsync().Result;
				StreamReader reader = new StreamReader(stream);
				operationResult = reader.ReadToEnd();

			}, this.ApiConfiguration.Settings.ApiSettings.PollyRetryCount, () =>
			{
				return null;
			});
			
			return operationResult;
		}

		public async Task<bool> DeleteAsync(string url, string accessToken)
		{
			bool operationResult = false;

			await this.PollyService.RetryControl<Exception>(async (context) =>
			{
				HttpRequestMessage request = new HttpRequestMessage(new HttpMethod(HTTPMethod.DELETE.ToString()), accessToken == null ? url : $"{url + accessToken}");

				HttpResponseMessage resultsResponse = await this.HttpClient.SendAsync(request);

				if (resultsResponse.StatusCode != System.Net.HttpStatusCode.Accepted || resultsResponse.StatusCode != System.Net.HttpStatusCode.OK)
				{
					this.Logger.LogError($"Delete failed - invalid Status Code - Result Status Code:{resultsResponse.StatusCode}");
					operationResult = false;
				}
				else
				{
					operationResult = true;
				}

			}, this.ApiConfiguration.Settings.ApiSettings.PollyRetryCount, () =>
			{
				operationResult = false;
				return null;
			});

			return operationResult;
		}

		public async Task<bool> PostAsyncWithBearerToken(string url, string jsonValue, string authenticationBearerToken)
		{
			bool operationResult = false;

			await this.PollyService.RetryControl<Exception>(async (context) =>
			{
				HttpRequestMessage request = new HttpRequestMessage(new HttpMethod(HTTPMethod.POST.ToString()), url);

				request.Content = new StringContent(jsonValue, Encoding.UTF8, "application/json");

				if (!string.IsNullOrEmpty(authenticationBearerToken))
					this.HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authenticationBearerToken);
				
				HttpResponseMessage resultsResponse = await this.HttpClient.SendAsync(request);

				if (!(resultsResponse.StatusCode == System.Net.HttpStatusCode.Accepted || resultsResponse.StatusCode == System.Net.HttpStatusCode.OK))
				{
					this.Logger.LogError($"Post to failed - invalid Status Code - Result Status Code:{resultsResponse.StatusCode}");
					operationResult = false;
				}
				else
				{
					operationResult = true;
				}

			}, this.ApiConfiguration.Settings.ApiSettings.PollyRetryCount, () =>
			{
				operationResult = false;
				return null;
			});

			return operationResult;
		}

		public async Task<string> PostAsync(string url, string jsonValue,string accessToken = null)
		{
			string operationResult = null;

			await this.PollyService.RetryControl<Exception>(async (context) =>
			{
				HttpRequestMessage request = new HttpRequestMessage(new HttpMethod(HTTPMethod.POST.ToString()), accessToken == null ? url : $"{url + accessToken}");

				request.Content = new StringContent(jsonValue, Encoding.UTF8, "application/json");
				
				HttpResponseMessage resultsResponse = await this.HttpClient.SendAsync(request);

				if (!(resultsResponse.StatusCode == System.Net.HttpStatusCode.Accepted || resultsResponse.StatusCode == System.Net.HttpStatusCode.OK))
				{
					this.Logger.LogError($"Post to failed - invalid Status Code - Result Status Code:{resultsResponse.StatusCode}");
				}
				else
				{
					operationResult = await resultsResponse.Content.ReadAsStringAsync();
				}

			}, this.ApiConfiguration.Settings.ApiSettings.PollyRetryCount, () =>
			{
				return null;
			});

			return operationResult;
		}
	}

	public enum HTTPMethod
	{
		POST,
		GET,
		PATCH,
		DELETE
	}
}
