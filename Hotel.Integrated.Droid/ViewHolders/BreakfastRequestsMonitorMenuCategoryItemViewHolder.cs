using System;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AndroidX.RecyclerView.Widget;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.ViewHolders
{
	public class BreakfastRequestsMonitorMenuCategoryItemViewHolder : RecyclerView.ViewHolder
	{
		public TextView TextViewBreakfastCategoryItemTitle { get; }
		
		public BreakfastRequestsMonitorMenuCategoryItemViewHolder(View itemView) : base(itemView)
		{
			this.TextViewBreakfastCategoryItemTitle = itemView.FindViewById<TextView>(Resource.Id.breakfast_request_monitor_menu_category_item_title_textview);
		}

		public BreakfastRequestsMonitorMenuCategoryItemViewHolder(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{

		}
	}
}