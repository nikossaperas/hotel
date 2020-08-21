using System.Collections.Concurrent;
using System.Threading;
using Api.Interfaces;

namespace Api.Services.Locker
{
	public class Locker: ILocker
	{
		private ConcurrentDictionary<string, SemaphoreSlim> LockerDictionary { get; set; }
		public Locker()
		{

		}

		public void Start()
		{
			this.LockerDictionary = new ConcurrentDictionary<string, SemaphoreSlim>();
		}

		public SemaphoreSlim GetLockObject(string key)
		{
		  return this.LockerDictionary.GetOrAdd(key,new SemaphoreSlim(0));
		}

		public void ReleaseKey(string key)
		{
			SemaphoreSlim semaphoreSlim;
			if (this.LockerDictionary.TryGetValue(key, out semaphoreSlim))
			{
				if (semaphoreSlim.CurrentCount == 0)
				{
					this.LockerDictionary.TryRemove(key, out semaphoreSlim);
				}

				semaphoreSlim?.Release();
			}
		}
	}
}
