using Framework.Interfaces;
using System;
using System.Threading.Tasks;

namespace Api.Helpers.Concurrency
{
	public interface IAggregateCriticalSection<TKey, TAggregateRootEntity> where TAggregateRootEntity : IThreadSafeRequest
	{
		Task<IDisposable> EnterAsync(params TKey[] ids);

		bool IsLocked(TKey key);

		int WaitingThreads{get;}
	}

	public class AggregateCriticalSection<TKey, TAggregateRootEntity> : IAggregateCriticalSection<TKey, TAggregateRootEntity> where TAggregateRootEntity : IThreadSafeRequest
	{
		private KeyLockingCriticalSection<TKey> _lock;

		/// <summary>
		/// Constructor of the class
		/// </summary>
		public AggregateCriticalSection()
		{
			_lock = new KeyLockingCriticalSection<TKey>();
		}

		/// <summary>
		/// Method for "locking" sections with a list of ids.
		/// </summary>
		/// <param name="ids">long[] - array of the ids of the critical section objects</param>
		/// <returns>Task<IDisposable> - a task that wraps an IDisposable object</returns>
		public Task<IDisposable> EnterAsync(params TKey[] ids) => _lock.EnterAsync(ids);

		public bool IsLocked(TKey key)
		{
			return _lock.IsLocked(key);
		}

		public int WaitingThreads
		{
			get{ return _lock.WaitingThreds; }
		}
	}
}
