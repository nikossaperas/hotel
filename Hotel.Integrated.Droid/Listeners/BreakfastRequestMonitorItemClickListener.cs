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
	public class BreakfastRequestMonitorItemClickListener
	{
		private WeakReference<RecyclerView> breakfastRequestMonitorRecycler;
		private WeakReference<BreakfastRequestMonitorRequestsFragment> breakfastRequestMonitorFragment;

		public BreakfastRequestMonitorItemClickListener(RecyclerView recycler, BreakfastRequestMonitorRequestsFragment fragment)
		{
			this.breakfastRequestMonitorRecycler = new WeakReference<RecyclerView>(recycler);
			this.breakfastRequestMonitorFragment = new WeakReference<BreakfastRequestMonitorRequestsFragment>(fragment);
		}

		public void OnClick(View senderView, View itemView)
		{
			breakfastRequestMonitorRecycler.TryGetTarget(out RecyclerView recycler);
			breakfastRequestMonitorFragment.TryGetTarget(out BreakfastRequestMonitorRequestsFragment fragment);

			if (recycler != null && fragment != null)
			{
				int itemPosition = recycler.GetChildAdapterPosition(itemView);
				BreakfastRequestsMonitorItemsAdapter adapter = recycler.GetAdapter() as BreakfastRequestsMonitorItemsAdapter;
				BreakfastRequestsMonitorItemViewHolder holder = recycler.FindViewHolderForAdapterPosition(itemPosition) as BreakfastRequestsMonitorItemViewHolder;

				if (adapter != null && holder != null)
				{
					BreakfastRequest breakfastRequestModelItem = adapter.GetModel().ElementAt(itemPosition);

					//View Image Clicked
					if (senderView.Id == Resource.Id.breakfast_request_monitor_item_image)
					{
						fragment.HandleButtonViewClick(breakfastRequestModelItem.Key);
					}
					//Button A Clicked
					else if (senderView.Id == Resource.Id.breakfast_request_monitor_item_button_A)
					{
						holder.ButtonA.Enabled = false;
						holder.ButtonB.Enabled = false;
						holder.ErrorImage.Visibility = ViewStates.Gone;
						holder.ProgressBarForButtonA.Visibility = ViewStates.Visible;
						fragment.HandleButtonAClick(breakfastRequestModelItem.Key, breakfastRequestModelItem.Status);
					}
					//Button B Clicked
					else if (senderView.Id == Resource.Id.breakfast_request_monitor_item_button_B)
					{
						holder.ButtonA.Enabled = false;
						holder.ButtonB.Enabled = false;
						holder.ErrorImage.Visibility = ViewStates.Gone;
						holder.ProgressBarForButtonB.Visibility = ViewStates.Visible;
						fragment.HandleButtonBClick(breakfastRequestModelItem.Key, breakfastRequestModelItem.Status);
					}
				}
			}
		}
	}
}