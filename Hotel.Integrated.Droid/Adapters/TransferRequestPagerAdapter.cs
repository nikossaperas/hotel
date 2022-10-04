using System.Linq;
using Android.Views;
using Android.Widget;
using AndroidX.ViewPager.Widget;
using Framework.Common;
using Hotel.Integrated.Droid.Helpers;
using Java.Lang;
using Object = Java.Lang.Object;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Adapters
{
	public class TransferRequestPagerAdapter : PagerAdapter
	{
		private View.IOnClickListener buttonClickListener;

		private Button pickUpButton;
		private TextView pickUpTextView;
		private ProgressBar pickUpProgressBar;

		private Button destinationButton;
		private TextView destinationTextView;
		private ProgressBar destinationProgressBar;

		private Button submitTransferRequestButton;
		private TextView submitPickUpTextView;
		private TextView submitDestinationTextView;
		private TextView submitTransferRequestCostTextView;
		private ProgressBar submitProgressBar;

		private bool pickUpProgressBarLoading;

		public TransferRequestPagerAdapter(View.IOnClickListener buttonClickListener)
		{
			this.buttonClickListener = buttonClickListener;
		}

		public override Object InstantiateItem(ViewGroup container, int position)
		{
			TransferRequestViewModel model = TransferRequestViewModel.GetTransferRequestViewModels().ElementAt(position);
			LayoutInflater inflater = LayoutInflater.From(container.Context);
			ViewGroup layout = (ViewGroup)inflater?.Inflate(model.GetLayoutResId(), container, false);
			SetLayout(position, layout);
			container.AddView(layout);
			return layout;
		}

		private void SetLayout(int mode, View view)
		{
			switch (mode)
			{
				case (int)Enums.TransferRequestMode.PickUp:
					{
						this.pickUpTextView = view.FindViewById<TextView>(Resource.Id.transfer_request_pickup_location_textview);
						this.pickUpProgressBar = view.FindViewById<ProgressBar>(Resource.Id.transfer_request_pickup_progress);
						this.pickUpButton = view.FindViewById<Button>(Resource.Id.transfer_request_pickup_location_button);
						
						if (this.pickUpTextView == null || this.pickUpProgressBar == null || this.pickUpButton == null)
							break;

						this.pickUpButton.SetOnClickListener(this.buttonClickListener);
						this.pickUpTextView.Text = "Current Location";
						this.pickUpButton.Enabled = false;
						this.pickUpProgressBar.Visibility = ViewStates.Gone;

						this.pickUpProgressBar.Visibility = this.pickUpProgressBarLoading ? ViewStates.Visible : ViewStates.Gone;

						break;
					}
				case (int)Enums.TransferRequestMode.Destination:
					{
						this.destinationTextView = view.FindViewById<TextView>(Resource.Id.transfer_request_destination_location_textview);
						this.destinationProgressBar = view.FindViewById<ProgressBar>(Resource.Id.transfer_request_destination_progress);
						this.destinationButton = view.FindViewById<Button>(Resource.Id.transfer_request_destination_location_button);
						
						if (this.destinationTextView == null || this.destinationProgressBar == null || this.destinationButton == null)
							break;

						this.destinationButton.SetOnClickListener(this.buttonClickListener);
						break;
					}
				case (int)Enums.TransferRequestMode.RequestTransfer:
					{
						this.submitPickUpTextView = view.FindViewById<TextView>(Resource.Id.transfer_request_submit_request_textview_pick_up);
						this.submitDestinationTextView = view.FindViewById<TextView>(Resource.Id.transfer_request_submit_request_textview_destination);
						this.submitProgressBar = view.FindViewById<ProgressBar>(Resource.Id.transfer_request_submit_request_progress);
						this.submitTransferRequestButton = view.FindViewById<Button>(Resource.Id.transfer_request_submit_request_location_button);
						this.submitTransferRequestCostTextView = view.FindViewById<TextView>(Resource.Id.transfer_request_submit_request_textview_cost);
						
						this.submitTransferRequestButton?.SetOnClickListener(this.buttonClickListener);
						break;
					}
				default:
					{
						break;
					}
			}
		}

		public override void DestroyItem(ViewGroup container, int position, Java.Lang.Object @object)
		{
			//remove all listeners
			switch (position)
			{
				case (int)Enums.TransferRequestMode.PickUp:
					{
						this.pickUpButton?.SetOnClickListener(null);
						break;
					}
				case (int)Enums.TransferRequestMode.Destination:
					{
						this.destinationButton?.SetOnClickListener(null);
						break;
					}
				case (int)Enums.TransferRequestMode.RequestTransfer:
					{
						this.submitTransferRequestButton?.SetOnClickListener(null);
						break;
					}
				default:
					{

						break;
					}
			}

			container.RemoveView((View)@object);
		}

		public override int Count => TransferRequestViewModel.GetTransferRequestViewModels().Count;

		public override bool IsViewFromObject(View view, Object @object)
		{
			return view == @object;
		}

		public override ICharSequence GetPageTitleFormatted(int position)
		{
			return new Java.Lang.String("");
		}

		public void DisableButton(int mode)
		{
			switch (mode)
			{
				case (int)Enums.TransferRequestMode.PickUp:
					{
						if (this.pickUpButton != null)
						{
							this.pickUpButton.Enabled = false;
						}
						break;
					}
				case (int)Enums.TransferRequestMode.Destination:
					{
						if (this.destinationButton != null)
						{
							this.destinationButton.Enabled = false;
						}
						break;
					}
				case (int)Enums.TransferRequestMode.RequestTransfer:
					{
						if (this.submitTransferRequestButton != null)
						{
							this.submitTransferRequestButton.Enabled = false;
						}
						break;
					}
			}
		}
		
		public void EnableButton(int mode)
		{
			switch (mode)
			{
				case (int)Enums.TransferRequestMode.PickUp:
					{
						if (this.pickUpButton != null)
						{
							this.pickUpButton.Enabled = true;
						}
						break;
					}
				case (int)Enums.TransferRequestMode.Destination:
					{
						if (this.destinationButton != null)
						{
							this.destinationButton.Enabled = true;
						}
						break;
					}
				case (int)Enums.TransferRequestMode.RequestTransfer:
					{
						if (this.submitTransferRequestButton != null)
						{
							this.submitTransferRequestButton.Enabled = true;
						}
						break;
					}
			}
		}

		public void DisableProgressBar(int mode)
		{
			switch (mode)
			{
				case (int)Enums.TransferRequestMode.PickUp:
					{
						this.pickUpProgressBarLoading = false;
						if (this.pickUpProgressBar != null)
						{
							this.pickUpProgressBar.Visibility = ViewStates.Gone;
						}
						break;
					}
				case (int)Enums.TransferRequestMode.Destination:
					{
						if (this.destinationProgressBar != null)
						{
							this.destinationProgressBar.Visibility = ViewStates.Gone;
						}
						break;
					}
				case (int)Enums.TransferRequestMode.RequestTransfer:
					{
						if (this.submitProgressBar != null)
						{
							this.submitProgressBar.Visibility = ViewStates.Gone;
						}
						break;
					}
			}
		}

		public void EnableProgressBar(int mode)
		{
			switch (mode)
			{
				case (int)Enums.TransferRequestMode.PickUp:
					{
						this.pickUpProgressBarLoading = true;
						if (this.pickUpProgressBar != null)
						{
							this.pickUpProgressBar.Visibility = ViewStates.Visible;
						}
						break;
					}
				case (int)Enums.TransferRequestMode.Destination:
					{
						if (this.destinationProgressBar != null)
						{
							this.destinationProgressBar.Visibility = ViewStates.Visible;
						}
						break;
					}
				case (int)Enums.TransferRequestMode.RequestTransfer:
					{
						if (this.submitProgressBar != null)
						{
							this.submitProgressBar.Visibility = ViewStates.Visible;
						}
						break;
					}
			}
		}

		public void SetText(int mode, string text, string text2 = null, string text3 = null)
		{
			switch (mode)
			{
				case (int)Enums.TransferRequestMode.PickUp:
					{
						if (this.pickUpTextView != null)
						{
							this.pickUpTextView.Text = text;
						}
						break;
					}
				case (int)Enums.TransferRequestMode.Destination:
					{
						if (this.destinationTextView != null)
						{
							this.destinationTextView.Text = text;
						}
						break;
					}
				case (int)Enums.TransferRequestMode.RequestTransfer:
					{
						if (this.submitPickUpTextView != null)
						{
							this.submitPickUpTextView.Text = text;
						}

						if (this.submitDestinationTextView != null)
						{
							this.submitDestinationTextView.Text = text2;
						}

						if (this.submitTransferRequestCostTextView != null)
						{
							this.submitTransferRequestCostTextView.Text = text3;
						}
						break;
					}
			}
		}
	}
}