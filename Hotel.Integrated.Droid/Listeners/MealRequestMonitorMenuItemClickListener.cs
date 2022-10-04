using System;
using System.Linq;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Hotel.Integrated.Droid.Adapters;
using Hotel.Integrated.Droid.ViewHolders;
using Hotel.Integrated.Droid.Fragments;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Listeners
{
	public class MealRequestMonitorMenuItemClickListener
	{
		private WeakReference<RecyclerView> mealRequestMonitorRecycler;
		private WeakReference<MealRequestMonitorMenuFragment> mealRequestMonitorFragment;

		public MealRequestMonitorMenuItemClickListener(RecyclerView recycler, MealRequestMonitorMenuFragment fragment)
		{
			this.mealRequestMonitorRecycler = new WeakReference<RecyclerView>(recycler);
			this.mealRequestMonitorFragment = new WeakReference<MealRequestMonitorMenuFragment>(fragment);
		}

		public void OnClick(View senderView, View itemView)
		{
			mealRequestMonitorRecycler.TryGetTarget(out RecyclerView recycler);
			mealRequestMonitorFragment.TryGetTarget(out MealRequestMonitorMenuFragment fragment);

			if (recycler != null && fragment != null)
			{
				int itemPosition = recycler.GetChildAdapterPosition(itemView);
				MealRequestsMonitorMenuAdapter adapter = recycler.GetAdapter() as MealRequestsMonitorMenuAdapter;
				RecyclerView.ViewHolder holder = recycler.FindViewHolderForAdapterPosition(itemPosition) as MealRequestsMonitorMenuItemViewHolder;

				if (adapter != null && holder != null)
				{
					MealMenuItemFlatModel mealRequestModelItem = adapter.GetModel().ElementAt(itemPosition);

					//Delete View Image Clicked
					if (senderView.Id == Resource.Id.meal_request_monitor_menu_item_delete_image_view)
					{
						fragment.HandleDeleteButtonViewClick(mealRequestModelItem.Id);
					}
					//check box check changed
					else if (senderView.Id == Resource.Id.meal_request_monitor_menu_item_is_available_checkbox)
					{
						fragment.HandleIsAvailableChange(mealRequestModelItem.Id, !mealRequestModelItem.IsAvailable);
					}
				}
			}
		}
	}
}