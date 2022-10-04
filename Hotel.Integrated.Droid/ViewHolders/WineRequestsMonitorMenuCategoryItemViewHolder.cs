using System;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AndroidX.RecyclerView.Widget;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.ViewHolders
{
	public class WineRequestsMonitorMenuCategoryItemViewHolder : RecyclerView.ViewHolder
	{
		public TextView TextViewWineCategoryItemTitle { get; }
		
		public WineRequestsMonitorMenuCategoryItemViewHolder(View itemView) : base(itemView)
		{
			this.TextViewWineCategoryItemTitle = itemView.FindViewById<TextView>(Resource.Id.wine_request_monitor_menu_category_item_title_textview);
		}

		public WineRequestsMonitorMenuCategoryItemViewHolder(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{

		}
	}
}