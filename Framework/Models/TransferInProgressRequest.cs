using Framework.Interfaces;

namespace Framework.Models
{
	public class TransferInProgressRequest: IRequestModel
	{
		public TransferInProgressRequest()
		{

		} 
		public string Key { get; set; }

		public string ServiceRequestKey { get; set; }

		public long RequestTime { get; set; }

		public string ClientLocation { get; set; }

		public string DriverLocation { get; set; }
	}
}
