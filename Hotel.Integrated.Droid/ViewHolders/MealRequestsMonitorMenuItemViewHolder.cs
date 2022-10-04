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
	public class MealRequestsMonitorMenuItemViewHolder : RecyclerView.ViewHolder
	{
		private MealRequestMonitorMenuItemClickListener ItemClickListener { get; set; }
		public TextView TextViewMealItemTitle { get; }
		public TextView TextViewMealItemShortDescription { get; }
		public TextView TextViewMealItemLongDescription { get; }
		public TextView TextViewMealItemPrice { get; }
		public CheckBox RadioButtonIsAvailable { get; }
		public AppCompatImageView DeleteItemImageView { get; }
		private RadioButtonCheckChangedListener IsAvailableCheckChangedListener { get; set; }

		public MealRequestsMonitorMenuItemViewHolder(View itemView) : base(itemView)
		{			
			TextViewMealItemTitle = itemView.FindViewById<TextView>(Resource.Id.meal_request_monitor_menu_item_title_textview);
			TextViewMealItemShortDescription = itemView.FindViewById<TextView>(Resource.Id.meal_request_monitor_menu_item_short_description_textview);
			TextViewMealItemLongDescription = itemView.FindViewById<TextView>(Resource.Id.meal_request_monitor_menu_item_long_description_textview);
			RadioButtonIsAvailable = itemView.FindViewById<CheckBox>(Resource.Id.meal_request_monitor_menu_item_is_available_checkbox);
			TextViewMealItemPrice = itemView.FindViewById<TextView>(Resource.Id.meal_request_monitor_menu_item_price_textview);
			DeleteItemImageView = itemView.FindViewById<AppCompatImageView>(Resource.Id.meal_request_monitor_menu_item_delete_image_view);
		}

		public MealRequestsMonitorMenuItemViewHolder(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{

		}

		public void SetItemClickListener(MealRequestMonitorMenuItemClickListener clickListener)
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
			private MealRequestMonitorMenuItemClickListener ItemClickListener { get; set; }
			private View SenderView { get; set; }
			private View ItemView { get; set; }

			public RadioButtonCheckChangedListener(MealRequestMonitorMenuItemClickListener clickListener, View senderView, View itemView)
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