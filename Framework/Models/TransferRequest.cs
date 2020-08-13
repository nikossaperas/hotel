using Framework.Interfaces;

namespace Framework.Models
{
	public class TransferRequest : IRequestModel
	{
		public string Key { get; set; }

		public long RequestTime { get; set; }
	}
}
