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
	public class WineRequestMonitorItemClickListener
	{
		private WeakReference<RecyclerView> WineRequestMonitorRecycler;
		private WeakReference<WineRequestMonitorRequestsFragment> WineRequestMonitorFragment;

		public WineRequestMonitorItemClickListener(RecyclerView recycler, WineRequestMonitorRequestsFragment fragment)
		{
			this.WineRequestMonitorRecycler = new WeakReference<RecyclerView>(recycler);
			this.WineRequestMonitorFragment = new WeakReference<WineRequestMonitorRequestsFragment>(fragment);
		}

		public void OnClick(View senderView, View itemView)
		{
			WineRequestMonitorRecycler.TryGetTarget(out RecyclerView recycler);
			WineRequestMonitorFragment.TryGetTarget(out WineRequestMonitorRequestsFragment fragment);

			if (recycler != null && fragment != null)
			{
				int itemPosition = recycler.GetChildAdapterPosition(itemView);
				WineRequestsMonitorItemsAdapter adapter = recycler.GetAdapter() as WineRequestsMonitorItemsAdapter;
				WineRequestsMonitorItemViewHolder holder = recycler.FindViewHolderForAdapterPosition(itemPosition) as WineRequestsMonitorItemViewHolder;

				if (adapter != null && holder != null)
				{
					WineRequest WineRequestModelItem = adapter.GetModel().ElementAt(itemPosition);

					//View Image Clicked
					if (senderView.Id == Resource.Id.wine_request_monitor_item_image)
					{
						fragment.HandleButtonViewClick(WineRequestModelItem.Key);
					}
					//Button A Clicked
					else if (senderView.Id == Resource.Id.wine_request_monitor_item_button_A)
					{
						holder.ButtonA.Enabled = false;
						holder.ButtonB.Enabled = false;
						holder.ErrorImage.Visibility = ViewStates.Gone;
						holder.ProgressBarForButtonA.Visibility = ViewStates.Visible;
						fragment.HandleButtonAClick(WineRequestModelItem.Key, WineRequestModelItem.Status);
					}
					//Button B Clicked
					else if (senderView.Id == Resource.Id.wine_request_monitor_item_button_B)
					{
						holder.ButtonA.Enabled = false;
						holder.ButtonB.Enabled = false;
						holder.ErrorImage.Visibility = ViewStates.Gone;
						holder.ProgressBarForButtonB.Visibility = ViewStates.Visible;
						fragment.HandleButtonBClick(WineRequestModelItem.Key, WineRequestModelItem.Status);
					}
				}
			}
		}
	}
}