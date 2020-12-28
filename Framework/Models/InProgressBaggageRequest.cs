using Framework.Interfaces;
using Newtonsoft.Json;

namespace Framework.Models
{
	public interface IOptionalPropertiesSerializationModel
	{ 
		[JsonIgnore]
		bool SkipBasicPropertiesSerialization { get; set; }
	}
	
	public class InProgressBaggageRequest : IOptionalPropertiesSerializationModel, IRequestModel
	{
		public InProgressBaggageRequest()
		{

		}

		public string Key { get; set; }
		public long RequestTime { get; set; }
		public bool SkipBasicPropertiesSerialization { get; set; }
		public bool ShouldSerializeKey()
		{
			return !(SkipBasicPropertiesSerialization);
		}
		public bool ShouldSerializeRequestTime()
		{
			return !(SkipBasicPropertiesSerialization);
		}
		public string BaggageRequestKey { get; set; }
		public string BaggageLat { get; set; }
		public string BaggageLng { get; set; }
	}
}
