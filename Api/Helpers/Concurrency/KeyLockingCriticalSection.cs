using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Api.Helpers.Concurrency
{
	public interface IKeySemaphoreMap<TKey>
	{
		bool TryGetValue(TKey key, out SemaphoreSlim value);

		SemaphoreSlim GetOrAdd(TKey key, SemaphoreSlim value);

		bool TryRemove(TKey key, out SemaphoreSlim value);
	}

	public class KeyLockingCriticalSection<TKey>
	{
		private IKeySemaphoreMap<TKey> _SemaphoreMap;
		private int _WaitingThreads = 0;

		public KeyLockingCriticalSection()
		{
			this._SemaphoreMap = (IKeySemaphoreMap<TKey>)new KeyLockingCriticalSection<TKey>.KeySemaphoreMap();
		}

		internal KeyLockingCriticalSection(IKeySemaphoreMap<TKey> semaphoreMap)
		{
			this._SemaphoreMap = semaphoreMap;
		}

		public async Task<IDisposable> EnterAsync(params TKey[] keys)
		{
			KeyLockingCriticalSection<TKey> container = this;
			if (keys == null)
				throw new ArgumentNullException(nameof(keys));
			if (keys.Length == 0)
				throw new ArgumentException("keys cannot be empty");
			TKey[] orderedKeys = ((IEnumerable<TKey>)keys).OrderBy<TKey, TKey>((Func<TKey, TKey>)(x => x)).ToArray<TKey>();
			SemaphoreSlim currentSync = new SemaphoreSlim(0);
			TKey[] keyArray = orderedKeys;
			for (int index = 0; index < keyArray.Length; ++index)
			{
				TKey key = keyArray[index];
				while (true)
				{
					SemaphoreSlim activeSync = container._SemaphoreMap.GetOrAdd(key, currentSync);
					if (ReferenceEquals(currentSync, activeSync))//(The currentSync that was added is the same as the activeSync returned - the key was not present, no need to wait)
						break;
					else//The key was present - need to wait
					{
						try
						{
							Interlocked.Increment(ref _WaitingThreads);
							await activeSync.WaitAsync();
						}
						finally
						{
							Interlocked.Decrement(ref _WaitingThreads);
						}
					}
				}
				key = default(TKey);
			}
			keyArray = (TKey[])null;
			return (IDisposable)new KeyLockingCriticalSection<TKey>.CriticalSectionContext(container, orderedKeys);
		}

		public bool IsLocked(TKey key)
		{
			SemaphoreSlim semaphoreSlim;
			if (this._SemaphoreMap.TryGetValue(key, out semaphoreSlim))
				return semaphoreSlim.CurrentCount == 0;
			return false;
		}

		public int WaitingThreds => this._WaitingThreads;
		
		private void ExitContext( KeyLockingCriticalSection<TKey>.CriticalSectionContext context)
		{
			SemaphoreSlim semaphoreSlim = (SemaphoreSlim)null;
			foreach (TKey key in context.Keys)
				this._SemaphoreMap.TryRemove(key, out semaphoreSlim);
			semaphoreSlim.Release(int.MaxValue);
		}

		private class CriticalSectionContext : IDisposable
		{
			private KeyLockingCriticalSection<TKey> _Container;
			private bool disposedValue;

			public IEnumerable<TKey> Keys { get; private set; }

			public CriticalSectionContext(KeyLockingCriticalSection<TKey> container, TKey[] keys)
			{
				this._Container = container;
				this.Keys = (IEnumerable<TKey>)keys;
			}

			~CriticalSectionContext()
			{
				this.DisposeInternal();
			}

			public void Dispose()
			{
				this.DisposeInternal();
				GC.SuppressFinalize((object)this);
			}

			private void DisposeInternal()
			{
				if (this.disposedValue)
					return;
				this._Container.ExitContext(this);
				this.disposedValue = true;
			}
		}

		private class KeySemaphoreMap : ConcurrentDictionary<TKey, SemaphoreSlim>, IKeySemaphoreMap<TKey>
		{
			SemaphoreSlim IKeySemaphoreMap<TKey>.GetOrAdd(TKey key, SemaphoreSlim value)
			{
				return this.GetOrAdd(key, value);
			}

			bool IKeySemaphoreMap<TKey>.TryRemove(TKey key, out SemaphoreSlim value)
			{
				return this.TryRemove(key, out value);
			}
		}
	}
}
