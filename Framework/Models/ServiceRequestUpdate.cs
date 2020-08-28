using Framework.Interfaces;

namespace Framework.Models
{
	public class ServiceRequestUpdate : IThreadSafeRequest, IAggregateRootEntity
	{
		public string RequestKey { get; set; }
		public string LockId => this.RequestKey;
	}
}
