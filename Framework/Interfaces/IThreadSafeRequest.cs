namespace Framework.Interfaces
{
	public interface IThreadSafeRequest
	{
		string LockId { get; }
	}
}
