using Api.Interfaces;

namespace Api.Models
{
	public class TransferRequestModel: IRequestModel
	{
		public string Key { get; set; }

		public long RequestTime { get; set; }
	}
}
