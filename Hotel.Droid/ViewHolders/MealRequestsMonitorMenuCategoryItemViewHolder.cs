using System;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AndroidX.RecyclerView.Widget;

namespace Hotel.Droid.ViewHolders
{
	public class MealRequestsMonitorMenuCategoryItemViewHolder : RecyclerView.ViewHolder
	{
		public TextView TextViewMealCategoryItemTitle { get; }
		
		public MealRequestsMonitorMenuCategoryItemViewHolder(View itemView) : base(itemView)
		{
			this.TextViewMealCategoryItemTitle = itemView.FindViewById<TextView>(Resource.Id.meal_request_monitor_menu_category_item_title_textview);
		}

		public MealRequestsMonitorMenuCategoryItemViewHolder(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{

		}
	}
}