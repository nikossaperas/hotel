using System;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AndroidX.AppCompat.Widget;
using AndroidX.RecyclerView.Widget;
using Hotel.Integrated.Droid.Listeners;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.ViewHolders
{
	public class BreakfastRequestsMonitorMenuItemViewHolder: RecyclerView.ViewHolder
	{
		private BreakfastRequestMonitorMenuItemClickListener ItemClickListener { get; set; }
		public TextView TextViewBreakfastItemTitle { get; }
		public TextView TextViewBreakfastItemShortDescription { get; }
		public TextView TextViewBreakfastItemLongDescription { get; }
		public TextView TextViewBreakfastItemPrice { get; }
		public CheckBox RadioButtonIsAvailable { get; }
		public AppCompatImageView DeleteItemImageView { get; }
		private RadioButtonCheckChangedListener IsAvailableCheckChangedListener { get; set; }

		public BreakfastRequestsMonitorMenuItemViewHolder(View itemView) : base(itemView)
		{			
			TextViewBreakfastItemTitle = itemView.FindViewById<TextView>(Resource.Id.breakfast_request_monitor_menu_item_title_textview);
			TextViewBreakfastItemShortDescription = itemView.FindViewById<TextView>(Resource.Id.breakfast_request_monitor_menu_item_short_description_textview);
			TextViewBreakfastItemLongDescription = itemView.FindViewById<TextView>(Resource.Id.breakfast_request_monitor_menu_item_long_description_textview);
			RadioButtonIsAvailable = itemView.FindViewById<CheckBox>(Resource.Id.breakfast_request_monitor_menu_item_is_available_checkbox);
			TextViewBreakfastItemPrice = itemView.FindViewById<TextView>(Resource.Id.breakfast_request_monitor_menu_item_price_textview);
			DeleteItemImageView = itemView.FindViewById<AppCompatImageView>(Resource.Id.breakfast_request_monitor_menu_item_delete_image_view);
		}

		public BreakfastRequestsMonitorMenuItemViewHolder(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{

		}

		public void SetItemClickListener(BreakfastRequestMonitorMenuItemClickListener clickListener)
		{
			this.ItemClickListener = clickListener;
		}

		public void BindSubscriptions()
		{
			DeleteItemImageView.Click -= DeleteItemImageView_Click;
			DeleteItemImageView.Click += DeleteItemImageView_Click;

			this.IsAvailableCheckChangedListener = new RadioButtonCheckChangedListener(this.ItemClickListener, this.RadioButtonIsAvailable, this.ItemView);
			RadioButtonIsAvailable.SetOnCheckedChangeListener(this.IsAvailableCheckChangedListener);
		}

		private void DeleteItemImageView_Click(object sender, EventArgs e)
		{
			this.ItemClickListener?.OnClick(sender as View, this.ItemView);
		}

		public void DisposeSubscriptions()
		{
			DeleteItemImageView.Click -= DeleteItemImageView_Click;

			this.IsAvailableCheckChangedListener.DisposeSubscriptions();
			RadioButtonIsAvailable?.SetOnCheckedChangeListener(null);
			this.ItemClickListener = null;
		}

		private class RadioButtonCheckChangedListener : Java.Lang.Object, CompoundButton.IOnCheckedChangeListener
		{
			private BreakfastRequestMonitorMenuItemClickListener ItemClickListener { get; set; }
			private View SenderView { get; set; }
			private View ItemView { get; set; }

			public RadioButtonCheckChangedListener(BreakfastRequestMonitorMenuItemClickListener clickListener, View senderView, View itemView)
			{
				this.ItemClickListener = clickListener;
				this.SenderView = senderView;
				this.ItemView = itemView;
			}

			public void OnCheckedChanged(CompoundButton buttonView, bool isChecked)
			{
				this.ItemClickListener?.OnClick(this.SenderView, this.ItemView);
			}

			public void DisposeSubscriptions()
			{
				this.ItemClickListener = null;
				this.ItemView = null;
				this.SenderView = null;
			}
		}
	}
}