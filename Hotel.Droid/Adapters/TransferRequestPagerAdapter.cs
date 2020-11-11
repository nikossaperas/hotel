using System.Linq;
using Android.Support.V4.View;
using Android.Views;
using Android.Widget;
using Hotel.Droid.Helpers;
using Java.Lang;
using static Framework.Common.Enums;

namespace Hotel.Droid.Adapters
{
	public class TransferRequestPagerAdapter : PagerAdapter
	{
		private View.IOnClickListener buttonClickListener;

		private Button PickUpButton;
		private TextView PickUpTextView;
		private ProgressBar PickUpProgressBar;

		private Button DestinationButton;
		private TextView DestinationTextView;
		private ProgressBar DestinationProgressBar;

		private Button SubmitTransferRequestButton;
		private TextView SubmitPickUpTextView;
		private TextView SubmitDestinationTextView;
		private TextView SubmitTransferRequestCostTextView;
		private ProgressBar SubmitProgressBar;

		public TransferRequestPagerAdapter(View.IOnClickListener buttonclickListener)
		{
			this.buttonClickListener = buttonclickListener;
		}

		public override Java.Lang.Object InstantiateItem(ViewGroup container, int position)
		{
			TransferRequestViewModel model = TransferRequestViewModel.GetTransferRequestViewModels().ElementAt(position);
			LayoutInflater inflater = LayoutInflater.From(container.Context);
			ViewGroup layout = (ViewGroup)inflater.Inflate(model.GetLayoutResId(), container, false);
			SetLayout(position, layout);
			container.AddView(layout);
			return layout;
		}

		private void SetLayout(int mode, View view)
		{
			switch (mode)
			{
				case (int)TransferRequestMode.PickUp:
					{
						this.PickUpTextView = view.FindViewById<TextView>(Resource.Id.transfer_request_pickup_location_textview);
						this.PickUpProgressBar = view.FindViewById<ProgressBar>(Resource.Id.transfer_request_pickup_progress);
						this.PickUpButton = view.FindViewById<Button>(Resource.Id.transfer_request_pickup_location_button);
						this.PickUpButton.SetOnClickListener(this.buttonClickListener);

						this.PickUpTextView.Text = "Current Location";
						this.PickUpButton.Enabled = false;
						this.PickUpProgressBar.Visibility = ViewStates.Gone;

						break;
					}
				case (int)TransferRequestMode.Destination:
					{
						this.DestinationTextView = view.FindViewById<TextView>(Resource.Id.transfer_request_destination_location_textview);
						this.DestinationProgressBar = view.FindViewById<ProgressBar>(Resource.Id.transfer_request_destination_progress);
						this.DestinationButton = view.FindViewById<Button>(Resource.Id.transfer_request_destination_location_button);
						this.DestinationButton.SetOnClickListener(this.buttonClickListener);
						break;
					}
				case (int)TransferRequestMode.RequestTransfer:
					{
						this.SubmitPickUpTextView = view.FindViewById<TextView>(Resource.Id.transfer_request_submit_request_textview_pick_up);
						this.SubmitDestinationTextView = view.FindViewById<TextView>(Resource.Id.transfer_request_submit_request_textview_destination);
						this.SubmitProgressBar = view.FindViewById<ProgressBar>(Resource.Id.transfer_request_submit_request_progress);
						this.SubmitTransferRequestButton = view.FindViewById<Button>(Resource.Id.transfer_request_submit_request_location_button);
						this.SubmitTransferRequestCostTextView = view.FindViewById<TextView>(Resource.Id.transfer_request_submit_request_textview_cost);
						this.SubmitTransferRequestButton.SetOnClickListener(this.buttonClickListener);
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
				case (int)TransferRequestMode.PickUp:
					{
						this.PickUpButton?.SetOnClickListener(null);
						break;
					}
				case (int)TransferRequestMode.Destination:
					{
						this.DestinationButton?.SetOnClickListener(null);
						break;
					}
				case (int)TransferRequestMode.RequestTransfer:
					{
						this.SubmitTransferRequestButton?.SetOnClickListener(null);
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

		public override bool IsViewFromObject(View view, Java.Lang.Object @object)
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
				case (int)TransferRequestMode.PickUp:
					{
						if (this.PickUpButton != null)
						{
							this.PickUpButton.Enabled = false;
						}
						break;
					}
				case (int)TransferRequestMode.Destination:
					{
						if (this.DestinationButton != null)
						{
							this.DestinationButton.Enabled = false;
						}
						break;
					}
				case (int)TransferRequestMode.RequestTransfer:
					{
						if (this.SubmitTransferRequestButton != null)
						{
							this.SubmitTransferRequestButton.Enabled = false;
						}
						break;
					}
			}
		}
		public void EnableButton(int mode)
		{
			switch (mode)
			{
				case (int)TransferRequestMode.PickUp:
					{
						if (this.PickUpButton != null)
						{
							this.PickUpButton.Enabled = true;
						}
						break;
					}
				case (int)TransferRequestMode.Destination:
					{
						if (this.DestinationButton != null)
						{
							this.DestinationButton.Enabled = true;
						}
						break;
					}
				case (int)TransferRequestMode.RequestTransfer:
					{
						if (this.SubmitTransferRequestButton != null)
						{
							this.SubmitTransferRequestButton.Enabled = true;
						}
						break;
					}
			}
		}

		public void DisableProrgessBar(int mode)
		{
			switch (mode)
			{
				case (int)TransferRequestMode.PickUp:
					{
						if (this.PickUpProgressBar != null)
						{
							this.PickUpProgressBar.Visibility = ViewStates.Invisible;
						}
						break;
					}
				case (int)TransferRequestMode.Destination:
					{
						if (this.DestinationProgressBar != null)
						{
							this.DestinationProgressBar.Visibility = ViewStates.Invisible;
						}
						break;
					}
				case (int)TransferRequestMode.RequestTransfer:
					{
						if (this.SubmitProgressBar != null)
						{
							this.SubmitProgressBar.Visibility = ViewStates.Invisible;
						}
						break;
					}
			}
		}
		public void EnableProrgessBar(int mode)
		{
			switch (mode)
			{
				case (int)TransferRequestMode.PickUp:
					{
						if (this.PickUpProgressBar != null)
						{
							this.PickUpProgressBar.Visibility = ViewStates.Visible;
						}
						break;
					}
				case (int)TransferRequestMode.Destination:
					{
						if (this.DestinationProgressBar != null)
						{
							this.DestinationProgressBar.Visibility = ViewStates.Visible;
						}
						break;
					}
				case (int)TransferRequestMode.RequestTransfer:
					{
						if (this.SubmitProgressBar != null)
						{
							this.SubmitProgressBar.Visibility = ViewStates.Visible;
						}
						break;
					}
			}
		}

		public void SetText(int mode, string text, string text2 = null, string text3 = null)
		{
			switch (mode)
			{
				case (int)TransferRequestMode.PickUp:
					{
						if (this.PickUpTextView != null)
						{
							this.PickUpTextView.Text = text;
						}
						break;
					}
				case (int)TransferRequestMode.Destination:
					{
						if (this.DestinationTextView != null)
						{
							this.DestinationTextView.Text = text;
						}
						break;
					}
				case (int)TransferRequestMode.RequestTransfer:
					{
						if (this.SubmitPickUpTextView != null)
						{
							this.SubmitPickUpTextView.Text = text;
						}

						if (this.SubmitDestinationTextView != null)
						{
							this.SubmitDestinationTextView.Text = text2;
						}

						if (this.SubmitTransferRequestCostTextView != null)
						{
							this.SubmitTransferRequestCostTextView.Text = text3;
						}
						break;
					}
			}
		}
	}
}