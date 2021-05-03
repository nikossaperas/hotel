using Framework.Interfaces;

namespace Framework.Models
{
	public class BreakfastMenuUpdate : IThreadSafeRequest, IAggregateRootEntity
	{
		public static string BreakfastMenuUpdateLockId { get { return nameof(BreakfastMenuUpdate); } }

		public string LockId => BreakfastMenuUpdate.BreakfastMenuUpdateLockId;
	}
}
