using Framework.Interfaces;

namespace Framework.Models
{
	public class InProgressBaggageRequest : IRequestModel
	{
		public string Key { get; set; }
		public string BaggageRequestKey { get; set; }
		public long RequestTime { get; set; }
		public string BaggageLat { get; set; }
		public string BaggageLng { get; set; }
	}
}
