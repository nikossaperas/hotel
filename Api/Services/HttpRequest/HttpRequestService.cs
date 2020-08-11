using Api.Configuration;
using Api.Services.Polly;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Api.Services.HttpRequest
{
	public interface IHttpRequestService
	{
		Task<bool> PatchAsync(string url, string value, string accessToken = null);
		Task<string> GetAsync(string url, string accessToken = null);
		Task<bool> DeleteAsync(string url, string accessToken = null);
	}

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
				var request = new HttpRequestMessage(new HttpMethod(HTTPMethod.PATCH.ToString()), accessToken == null ? url : $"{url + accessToken}");
				request.Content = new StringContent(jsonValue, Encoding.UTF8, "application/json");

				var resultsResponse = await this.HttpClient.SendAsync(request);

				if (!(resultsResponse.StatusCode == System.Net.HttpStatusCode.Accepted || resultsResponse.StatusCode == System.Net.HttpStatusCode.OK))
				{
					this.Logger.LogError($"Patch to Firebase failed - invalid Status Code - Result Status Code:{resultsResponse.StatusCode}");
					operationResult = false;
				}

				operationResult = true;

			}, this.ApiConfiguration.Settings.ApiSettings.PollyRetryCount, () =>
			{
				operationResult = false;
				return null;
			});

			return operationResult;
		}

		public async Task<string> GetAsync(string url,string accessToken = null)
		{
			string operationResult = null;

			await this.PollyService.RetryControl<Exception>(async (context) =>
			{
				var request = new HttpRequestMessage(new HttpMethod(HTTPMethod.GET.ToString()), accessToken == null ? url : $"{url + accessToken}");
				
				var resultsResponse = await this.HttpClient.SendAsync(request);

				if (!(resultsResponse.StatusCode == System.Net.HttpStatusCode.OK))
				{
					this.Logger.LogError($"Get to Firebase failed - invalid Status Code - Result Status Code:{resultsResponse.StatusCode}");					
				}

				operationResult = await resultsResponse.Content.ReadAsStringAsync();

			}, this.ApiConfiguration.Settings.ApiSettings.PollyRetryCount, () =>
			{				
				return null;
			});


			return operationResult;
		}
	
	    public async Task<bool> DeleteAsync(string url, string accessToken = null)
		{
			bool operationResult = false;

			await this.PollyService.RetryControl<Exception>(async (context) =>
			{
				var request = new HttpRequestMessage(new HttpMethod(HTTPMethod.DELETE.ToString()), accessToken == null ? url : $"{url + accessToken}");
				
				var resultsResponse = await this.HttpClient.SendAsync(request);

				if (!(resultsResponse.StatusCode == System.Net.HttpStatusCode.Accepted))
				{
					this.Logger.LogError($"Delete to Firebase failed - invalid Status Code - Result Status Code:{resultsResponse.StatusCode}");
					operationResult = false;
				}

				operationResult = true;

			}, this.ApiConfiguration.Settings.ApiSettings.PollyRetryCount, () =>
			{
				operationResult = false;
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
