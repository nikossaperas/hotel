using Api.Configuration;
using Api.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Api.Services.HttpRequest
{
    public class HttpRequestService : IHttpRequestService
    {

        private ApiConfiguration ApiConfiguration { get; set; }
        private ILogger<HttpRequestService> Logger { get; set; }
        private IPollyService PollyService { get; set; }

        public HttpRequestService(IPollyService pollyService, IOptionsSnapshot<ApiConfiguration> applicationConfiguration, ILogger<HttpRequestService> logger)
        {
            this.ApiConfiguration = applicationConfiguration.Value;
            this.Logger = logger;
            this.PollyService = pollyService;
        }

        public async Task<bool> PatchAsync(string url, string jsonValue, string accessToken = null)
        {
            HttpClient httpClient = new HttpClient();

            bool operationResult = false;

            try
            {
                await this.PollyService.RetryControl<Exception>(async (context) =>
                {
                    HttpRequestMessage request = new HttpRequestMessage(new HttpMethod(HTTPMethod.PATCH.ToString()), accessToken == null ? url : $"{url + accessToken}");
                    request.Content = new StringContent(jsonValue, Encoding.UTF8, "application/json");

                    HttpResponseMessage resultsResponse = await httpClient.SendAsync(request);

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
                    return Task.CompletedTask;
                });
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
            }
            finally
            {
                httpClient.Dispose();
            }

            return operationResult;
        }

        public async Task<string> GetAsync(string url, string accessToken = null)
        {
            HttpClient httpClient = new HttpClient();

            string operationResult = null;

            try
            {
                await this.PollyService.RetryControl<Exception>(async (context) =>
                {
                    string sendurl = accessToken == null ? url : url + accessToken;

                    HttpResponseMessage resultsResponse = await httpClient.GetAsync(sendurl);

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
                    return Task.CompletedTask;
                });
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
            }
            finally
            {
                httpClient.Dispose();
            }

            return operationResult;
        }

        public async Task<bool> DeleteAsync(string url, string accessToken)
        {
            HttpClient httpClient = new HttpClient();
            bool operationResult = false;

            try
            {
                await this.PollyService.RetryControl<Exception>(async (context) =>
                {
                    HttpRequestMessage request = new HttpRequestMessage(new HttpMethod(HTTPMethod.DELETE.ToString()), accessToken == null ? url : $"{url + accessToken}");

                    HttpResponseMessage resultsResponse = await httpClient.SendAsync(request);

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
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
            }
            finally
            {
                httpClient.Dispose();
            }

            return operationResult;
        }

        public async Task<bool> PostJsonAsyncWithBearerToken(string url, string jsonValue, string authenticationBearerToken)
        {
            HttpClient httpClient = new HttpClient();
            bool operationResult = false;

            try
            {
                await this.PollyService.RetryControl<Exception>(async (context) =>
                {
                    HttpRequestMessage request = new HttpRequestMessage(new HttpMethod(HTTPMethod.POST.ToString()), url);

                    request.Content = new StringContent(jsonValue, Encoding.UTF8, "application/json");

                    if (!string.IsNullOrEmpty(authenticationBearerToken))
                        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authenticationBearerToken);

                    HttpResponseMessage resultsResponse = await httpClient.SendAsync(request);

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
                    return Task.CompletedTask;
                });
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
            }
            finally
            {
                httpClient.Dispose();
            }

            return operationResult;
        }

        public async Task<string> PostJsonAsync(string url, string jsonValue, string accessToken = null)
        {
            HttpClient httpClient = new HttpClient();

            string operationResult = null;

            try
            {
                await this.PollyService.RetryControl<Exception>(async (context) =>
                {
                    HttpRequestMessage request = new HttpRequestMessage(new HttpMethod(HTTPMethod.POST.ToString()), accessToken == null ? url : $"{url + accessToken}");

                    request.Content = new StringContent(jsonValue, Encoding.UTF8, "application/json");

                    HttpResponseMessage resultsResponse = await httpClient.SendAsync(request);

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
                    return Task.CompletedTask;
                });
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
            }
            finally
            {
                httpClient.Dispose();
            }

            return operationResult;
        }

        public async Task<string> PostContnetAsync(string url, string textValue, string contentType, Dictionary<string, string> headers, string accessToken = null)
        {
            HttpClient httpClient = new HttpClient();

            string operationResult = null;

            try
            {
                await this.PollyService.RetryControl<Exception>(async (context) =>
                {
                    foreach (var header in headers.Keys)
                    {
                        httpClient.DefaultRequestHeaders.Add(header, headers[header]);
                    }

                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(contentType));

                    HttpRequestMessage request = new HttpRequestMessage(new HttpMethod(HTTPMethod.POST.ToString()), accessToken == null ? url : $"{url + accessToken}");

                    request.Content = new StringContent(textValue, Encoding.UTF8, contentType);

                    HttpResponseMessage resultsResponse = await httpClient.SendAsync(request);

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
                    return Task.CompletedTask;
                });
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
            }
            finally
            {
                httpClient.Dispose();
            }

            return operationResult;
        }

        public async Task<bool> PostContentAsyncWithBasicAuth(string url, string jsonValue, string basicAuthValue)
        {
            HttpClient httpClient = new HttpClient();
            bool operationResult = false;

            try
            {
                await this.PollyService.RetryControl<Exception>(async (context) =>
                {
                    HttpRequestMessage request = new HttpRequestMessage(new HttpMethod(HTTPMethod.POST.ToString()), url);

                    request.Content = new StringContent(jsonValue, Encoding.UTF8, "application/json");  

                    if (!string.IsNullOrEmpty(basicAuthValue))
                        httpClient.DefaultRequestHeaders.Authorization =  new AuthenticationHeaderValue("Basic", basicAuthValue);

                    HttpResponseMessage resultsResponse = await httpClient.SendAsync(request);

                    if (!resultsResponse.IsSuccessStatusCode)
                    {
                        var errorBody = await resultsResponse.Content.ReadAsStringAsync();
                        this.Logger.LogError($"Post to failed - invalid Status Code - Result Status Code:{resultsResponse.StatusCode}-{errorBody}");
                        operationResult = false;
                    }
                    else
                    {
                        operationResult = true;
                    }

                }, this.ApiConfiguration.Settings.ApiSettings.PollyRetryCount, () =>
                {
                    operationResult = false;
                    return Task.CompletedTask;
                });
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
            }
            finally
            {
                httpClient.Dispose();
            }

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
