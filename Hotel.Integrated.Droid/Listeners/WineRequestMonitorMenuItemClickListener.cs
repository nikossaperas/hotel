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
	public class WineRequestMonitorMenuItemClickListener
	{
			private WeakReference<RecyclerView> WineRequestMonitorRecycler;
		private WeakReference<WineRequestMonitorMenuFragment> WineRequestMonitorFragment;

		public WineRequestMonitorMenuItemClickListener(RecyclerView recycler, WineRequestMonitorMenuFragment fragment)
		{
			this.WineRequestMonitorRecycler = new WeakReference<RecyclerView>(recycler);
			this.WineRequestMonitorFragment = new WeakReference<WineRequestMonitorMenuFragment>(fragment);
		}

		public void OnClick(View senderView, View itemView)
		{
			WineRequestMonitorRecycler.TryGetTarget(out RecyclerView recycler);
			WineRequestMonitorFragment.TryGetTarget(out WineRequestMonitorMenuFragment fragment);

			if (recycler != null && fragment != null)
			{
				int itemPosition = recycler.GetChildAdapterPosition(itemView);
				WineRequestsMonitorMenuAdapter adapter = recycler.GetAdapter() as WineRequestsMonitorMenuAdapter;
				RecyclerView.ViewHolder holder = recycler.FindViewHolderForAdapterPosition(itemPosition) as WineRequestsMonitorMenuItemViewHolder;

				if (adapter != null && holder != null)
				{
					WineMenuItemFlatModel WineRequestModelItem = adapter.GetModel().ElementAt(itemPosition);

					//Delete View Image Clicked
					if (senderView.Id == Resource.Id.wine_request_monitor_menu_item_delete_image_view)
					{
						fragment.HandleDeleteButtonViewClick(WineRequestModelItem.Id);
					}
					//check box check changed
					else if (senderView.Id == Resource.Id.wine_request_monitor_menu_item_is_available_checkbox)
					{
						fragment.HandleIsAvailableChange(WineRequestModelItem.Id, !WineRequestModelItem.IsAvailable);
					}
				}
			}
		}
	}
}