using Framework.Common;

namespace Hotel.Droid.Interfaces
{
	public interface ITransferInProgressActivity
	{
		void HandleStatusUpdate(Enums.TransferRequestStatus newStatus, bool failed);

		void HandleTransferRequestInProgressStatusChange(string status, string key);

		void HandleCheckForInProgressTransferRequests(bool? inprogressTransferRequest);

		void HandleTransferInProgressOtherLocationChange(string otherLocationString);
	}
}