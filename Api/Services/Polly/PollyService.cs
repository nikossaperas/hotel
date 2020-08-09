using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Polly;
using Polly.Timeout;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Api.Configuration;
using System.Text;

namespace Api.Services.Polly
{
	public interface IPollyService
	{
		Task<TResult> RetryControl<TResult, TException>(Func<Context, Task<TResult>> onRetry, int retryCount, Func<Task> onFailure = null, IDictionary<string, object> contextData = null) where TException : Exception;
		Task RetryControl<TException>(Func<Context, Task> onRetry, int retryCount, Func<Task> onFailure = null, IDictionary<string, object> contextData = null) where TException : Exception;
		Task<TResult> RetryForeverControl<TResult, TException>(Func<Context, Task<TResult>> onRetry, Func<Task> onFailure = null, IDictionary<string, object> contextData = null) where TException : Exception;
		Task RetryForeverControl<TException>(Func<Context, Task> onRetry, Func<Task> onFailure = null, IDictionary<string, object> contextData = null) where TException : Exception;
		Task<TResult> RetryForeverWithTimeoutControl<TResult, TException>(Func<Context, Task<TResult>> onRetry, int timeout, Func<Task> onFailure = null, IDictionary<string, object> contextData = null) where TException : Exception;
		Task RetryForeverWithTimeoutControl<TException>(Func<Context, Task> onRetry, int timeout, Func<Task> onFailure = null, IDictionary<string, object> contextData = null) where TException : Exception;
	}

	public class PollyService : IPollyService
	{
		private List<IAsyncPolicy> Policies { get; set; }
		private ILogger<PollyService> Logger { get; set; }
		private ApiConfiguration ApiConfiguration { get; set; }

		public PollyService(IOptionsSnapshot<ApiConfiguration> applicationConfiguration, ILogger<PollyService> logger)
		{
			Policies = new List<IAsyncPolicy>();
			ApiConfiguration = applicationConfiguration.Value;
			Logger = logger;
		}

		public async Task RetryControl<TException>(Func<Context, Task> onRetry, int retryCount, Func<Task> onFailure = null, IDictionary<string, object> contextData = null) where TException : Exception
		{
			Func<Context, Task<object>> innerOnRetry = async (cntx) =>
			{
				await onRetry(cntx);
				return Task.FromResult(new object());
			};

			await RetryControl<object, TException>(innerOnRetry, retryCount, onFailure, contextData);
		}

		public async Task<TResult> RetryControl<TResult, TException>(Func<Context, Task<TResult>> onRetry, int retryCount, Func<Task> onFailure = null, IDictionary<string, object> contextData = null) where TException : Exception
		{
			PollyService policies = RetryPolicy<TException>(retryCount);

			return await GetPolicyExcutionResult(policies, onRetry, onFailure, contextData);
		}

		public async Task<TResult> RetryForeverControl<TResult, TException>(Func<Context, Task<TResult>> onRetry, Func<Task> onFailure = null, IDictionary<string, object> contextData = null) where TException : Exception
		{
			PollyService policies = RetryForEverPolicy<TException>();

			return await GetPolicyExcutionResult(policies, onRetry, onFailure, contextData);
		}

		public async Task RetryForeverControl<TException>(Func<Context, Task> onRetry, Func<Task> onFailure = null, IDictionary<string, object> contextData = null) where TException : Exception
		{
			Func<Context, Task<object>> innerOnRetry = async (cntx) =>
			{
				await onRetry(cntx);
				return Task.FromResult(new object());
			};

			await RetryForeverControl<object, TException>(innerOnRetry, onFailure, contextData);
		}

		public async Task<TResult> RetryForeverWithTimeoutControl<TResult, TException>(Func<Context, Task<TResult>> onRetry, int timeout, Func<Task> onFailure = null, IDictionary<string, object> contextData = null) where TException : Exception
		{
			PollyService policies = TimeOutPolicy(timeout).RetryForEverPolicy<TException>();

			return await GetPolicyExcutionResult(policies, onRetry, onFailure, contextData);
		}

		public async Task RetryForeverWithTimeoutControl<TException>(Func<Context, Task> onRetry, int timeout, Func<Task> onFailure = null, IDictionary<string, object> contextData = null) where TException : Exception
		{
			Func<Context, Task<object>> innerOnRetry = async (cntx) =>
			{
				await onRetry(cntx);
				return Task.FromResult(new object());
			};

			await RetryForeverWithTimeoutControl<object, TException>(innerOnRetry, timeout, onFailure, contextData);
		}

		private async Task<TResult> GetPolicyExcutionResult<TResult>(PollyService policies, Func<Context, Task<TResult>> onRetry, Func<Task> onFailure = null, IDictionary<string, object> contextData = null)
		{
			if (onFailure != null)
			{
				PolicyResult<TResult> policyResult = await policies.ExecuteAndCaptureAsync(onRetry, contextData);

				if (policyResult == null || policyResult.Outcome == OutcomeType.Failure)
				{
					await onFailure();
					return default(TResult);
				}
				else
				{
					if (policyResult.Result != null)
						return policyResult.Result;
					
					return default(TResult);
				}
			}
			else
			{
				return await policies.ExecuteAsync(onRetry, contextData);
			}
		}

		private PollyService TimeOutPolicy(int timeout)
		{
			var timeoutPolicy = Policy.TimeoutAsync(timeout, TimeoutStrategy.Pessimistic, (context, timeSpan, task) =>
			{
				task.ContinueWith(_task =>
				{
					if (_task.IsFaulted)
						Logger.LogError($"{context.PolicyKey} at {context.OperationKey}: execution timed out after {timeSpan.TotalSeconds} seconds. Task terminated with: {_task.Exception}.");
					else if (_task.IsCanceled)
						Logger.LogError($"{context.PolicyKey} at {context.OperationKey}: execution timed out after {timeSpan.TotalSeconds} seconds. Task cancelled.");
				});
				return task;
			});

			Policies.Add(timeoutPolicy);

			return this;
		}

		private PollyService RetryPolicy<TException>(int retryCount) where TException : Exception
		{
			var retryPolicy = Policy
			.Handle<TException>()
			.RetryAsync(retryCount,
			(exception, retryAttempt, context) =>
			{
				Logger.LogError($"{context.PolicyKey} at {context.OperationKey}: {retryAttempt} attempt. Task error: {exception}.");
			});
			Policies.Add(retryPolicy);

			return this;
		}

		private PollyService RetryForEverPolicy<TException>() where TException : Exception
		{
			var retryForEverPolicy = Policy
				.Handle<TException>(ex =>
				{
					Logger.LogError(ex, ex.Message);
					return true;
				})
				.WaitAndRetryForeverAsync(
				(retryAttempt, context) =>
				{
					double calculatedSeconds = (ApiConfiguration.Settings.ApiSettings.PollyMaxRetryDurationInSecondsArray.Length > retryAttempt - 1) ? ApiConfiguration.Settings.ApiSettings.PollyMaxRetryDurationInSecondsArray[retryAttempt - 1] : ApiConfiguration.Settings.ApiSettings.PollyMaxRetryDurationInSecondsArray.ToList().Last();

					TimeSpan timeSpan = TimeSpan.FromSeconds(calculatedSeconds);

					return timeSpan;
				},
				async (exception, retryAttempt, timeSpan, context) =>
				{
					Logger.LogError($"{context.PolicyKey} at {context.OperationKey}: execution retry after {timeSpan.TotalSeconds} seconds. Task error: {exception}.");
					if (retryAttempt == ApiConfiguration.Settings.ApiSettings.PollyRetryCount)
					{
						await SendEmail(exception, timeSpan, retryAttempt, context);
					}
				});

			Policies.Add(retryForEverPolicy);

			return this;
		}

		private async Task<TResult> ExecuteAsync<TResult>(Func<Context, Task<TResult>> onRetry, IDictionary<string, object> contextData = null)
		{
			if (Policies.Count == 1)
				return await Policies[0].ExecuteAsync(() => onRetry(null));

			var policyWrap = Policy.WrapAsync(Policies.ToArray());
			var res = await policyWrap.ExecuteAsync((context) => onRetry(context), contextData);

			Policies.Clear();

			return res;
		}

		private async Task<PolicyResult<TResult>> ExecuteAndCaptureAsync<TResult>(Func<Context, Task<TResult>> onRetry, IDictionary<string, object> contextData = null)
		{
			if (Policies.Count == 1)
				return await Policies[0].ExecuteAndCaptureAsync(() => onRetry(null));

			var policyWrap = Policy.WrapAsync(Policies.ToArray());
			var res = await policyWrap.ExecuteAndCaptureAsync((context) => onRetry(context), contextData);

			Policies.Clear();

			return res;
		}

		private async Task SendEmail(Exception exception, TimeSpan timeSpan, int retryAttempt, Context context)
		{
			var sb = new StringBuilder();
			sb.AppendLine("<h3><strong> Too many retries have failed! </strong></h3>");
			sb.AppendLine($"Current Retry: [{retryAttempt}]<br/>");
			sb.AppendLine($"Retrying Time: [{timeSpan.TotalMinutes}]<br/>");
			sb.AppendLine($"Exception Type: [{exception.GetType().ToString()}]<br/>");
			sb.AppendLine($"DateTime: [{DateTime.UtcNow}] <br/>");

			//TODO: Create an email service
			//await _emailService.Send(_applicationConfiguration.Settings.MailSettings.MessageSubject, sb.ToString());
			await Task.CompletedTask;
		}
	}
}
