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
	public class BreakfastRequestMonitorMenuItemClickListener
	{
			private WeakReference<RecyclerView> breakfastRequestMonitorRecycler;
		private WeakReference<BreakfastRequestMonitorMenuFragment> breakfastRequestMonitorFragment;

		public BreakfastRequestMonitorMenuItemClickListener(RecyclerView recycler, BreakfastRequestMonitorMenuFragment fragment)
		{
			this.breakfastRequestMonitorRecycler = new WeakReference<RecyclerView>(recycler);
			this.breakfastRequestMonitorFragment = new WeakReference<BreakfastRequestMonitorMenuFragment>(fragment);
		}

		public void OnClick(View senderView, View itemView)
		{
			breakfastRequestMonitorRecycler.TryGetTarget(out RecyclerView recycler);
			breakfastRequestMonitorFragment.TryGetTarget(out BreakfastRequestMonitorMenuFragment fragment);

			if (recycler != null && fragment != null)
			{
				int itemPosition = recycler.GetChildAdapterPosition(itemView);
				BreakfastRequestsMonitorMenuAdapter adapter = recycler.GetAdapter() as BreakfastRequestsMonitorMenuAdapter;
				RecyclerView.ViewHolder holder = recycler.FindViewHolderForAdapterPosition(itemPosition) as BreakfastRequestsMonitorMenuItemViewHolder;

				if (adapter != null && holder != null)
				{
					BreakfastMenuItemFlatModel breakfastRequestModelItem = adapter.GetModel().ElementAt(itemPosition);

					//Delete View Image Clicked
					if (senderView.Id == Resource.Id.breakfast_request_monitor_menu_item_delete_image_view)
					{
						fragment.HandleDeleteButtonViewClick(breakfastRequestModelItem.Id);
					}
					//check box check changed
					else if (senderView.Id == Resource.Id.breakfast_request_monitor_menu_item_is_available_checkbox)
					{
						fragment.HandleIsAvailableChange(breakfastRequestModelItem.Id, !breakfastRequestModelItem.IsAvailable);
					}
				}
			}
		}
	}
}