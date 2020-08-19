using System.Threading;

namespace Api.Interfaces
{
	public interface ILocker
	{
		void Start();
		SemaphoreSlim GetLockObject(string key);
		void ReleaseKey(string key);
	}
}
