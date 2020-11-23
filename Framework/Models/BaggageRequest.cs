using Framework.Common;
using Framework.Interfaces;

namespace Framework.Models
{
	public class BaggageRequest : IRequestModel
	{
		public string Key { get; set; }
		public long RequestTime { get; set; }
		public string BaggageLat { get; set; }
		public string BaggageLng { get; set; }
		public int RoomNumber { get; set; }
		public Enums.BaggageRequestStatus Status { get; set; }
		public string ActionData { get; set; }
	}
}
