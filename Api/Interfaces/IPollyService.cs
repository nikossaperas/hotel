using Polly;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Api.Interfaces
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
}
