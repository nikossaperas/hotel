using Framework.Common;

namespace Hotel.Integrated.Droid.Interfaces
{
	public interface ITransferInProgressActivity
	{
		void HandleStatusUpdate(Enums.TransferRequestStatus newStatus, bool failed);

		void HandleTransferRequestInProgressStatusChange(string status, string key);
		
		void HandleTransferInProgressOtherLocationChange(string otherLocationString);
	}
}