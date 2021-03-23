using Framework.Interfaces;
using System;
using System.Threading.Tasks;

namespace Api.Helpers.Concurrency
{
	public interface IThreadSafetyGuard<TKey, TAggregateRootEntity> where TAggregateRootEntity : IThreadSafeRequest
	{
		Task<IDisposable> Admit(TAggregateRootEntity request);

		bool IsLocked(TKey key);

		int WaitingThreads { get; }
	}

	public class ThreadSafetyGuard<TKey, TAggregateRootEntity> : IThreadSafetyGuard<TKey, TAggregateRootEntity> where TAggregateRootEntity : IThreadSafeRequest
	{
		private IAggregateCriticalSection<TKey, TAggregateRootEntity> _aggregateCriticalSection;

		public ThreadSafetyGuard(IAggregateCriticalSection<TKey, TAggregateRootEntity> aggregateCriticalSection)
		{
			_aggregateCriticalSection = aggregateCriticalSection;
		}

		public Task<IDisposable> Admit(TAggregateRootEntity aggregateRootEntity)
		{
			return _aggregateCriticalSection.EnterAsync((TKey)(object)aggregateRootEntity.LockId);
		}

		public bool IsLocked(TKey key)
		{
			return _aggregateCriticalSection.IsLocked(key);
		}

		public int WaitingThreads { get { return _aggregateCriticalSection.WaitingThreads; } }
	}
}
