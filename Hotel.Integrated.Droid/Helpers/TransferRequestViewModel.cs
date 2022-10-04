using System.Collections.Generic;
using Framework.Common;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Helpers
{
	public class TransferRequestViewModel
	{
		private int LayoutResId { get; set; }

		public TransferRequestViewModel(Enums.TransferRequestMode m, int resId)
		{
			this.LayoutResId = resId;
		}

		public int GetLayoutResId()
		{
			return this.LayoutResId;
		}

		public static List<TransferRequestViewModel> GetTransferRequestViewModels()
		{
			List<TransferRequestViewModel> models = new List<TransferRequestViewModel>
			{
				new TransferRequestViewModel(Enums.TransferRequestMode.PickUp,
					Resource.Layout.transfer_request_view_pager_pick_up_item),
				new TransferRequestViewModel(Enums.TransferRequestMode.Destination,
					Resource.Layout.transfer_request_view_pager_destination_item),
				new TransferRequestViewModel(Enums.TransferRequestMode.RequestTransfer,
					Resource.Layout.transfer_request_view_pager_submit_request_item)
			};
			return models;
		}
	}
}