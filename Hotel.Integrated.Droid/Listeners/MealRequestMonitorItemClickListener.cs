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
	public class MealRequestMonitorItemClickListener
	{
		private WeakReference<RecyclerView> mealRequestMonitorRecycler;
		private WeakReference<MealRequestMonitorRequestsFragment> mealRequestMonitorFragment;

		public MealRequestMonitorItemClickListener(RecyclerView recycler, MealRequestMonitorRequestsFragment fragment)
		{
			this.mealRequestMonitorRecycler = new WeakReference<RecyclerView>(recycler);
			this.mealRequestMonitorFragment = new WeakReference<MealRequestMonitorRequestsFragment>(fragment);
		}

		public void OnClick(View senderView, View itemView)
		{
			mealRequestMonitorRecycler.TryGetTarget(out RecyclerView recycler);
			mealRequestMonitorFragment.TryGetTarget(out MealRequestMonitorRequestsFragment fragment);

			if (recycler != null && fragment != null)
			{
				int itemPosition = recycler.GetChildAdapterPosition(itemView);
				MealRequestsMonitorItemsAdapter adapter = recycler.GetAdapter() as MealRequestsMonitorItemsAdapter;
				MealRequestsMonitorItemViewHolder holder = recycler.FindViewHolderForAdapterPosition(itemPosition) as MealRequestsMonitorItemViewHolder;

				if (adapter != null && holder != null)
				{
					MealRequest mealRequestModelItem = adapter.GetModel().ElementAt(itemPosition);

					//View Image Clicked
					if (senderView.Id == Resource.Id.meal_request_monitor_item_image)
					{
						fragment.HandleButtonViewClick(mealRequestModelItem.Key);
					}
					//Button A Clicked
					else if (senderView.Id == Resource.Id.meal_request_monitor_item_button_A)
					{
						holder.ButtonA.Enabled = false;
						holder.ButtonB.Enabled = false;
						holder.ErrorImage.Visibility = ViewStates.Gone;
						holder.ProgressBarForButtonA.Visibility = ViewStates.Visible;
						fragment.HandleButtonAClick(mealRequestModelItem.Key, mealRequestModelItem.Status);
					}
					//Button B Clicked
					else if (senderView.Id == Resource.Id.meal_request_monitor_item_button_B)
					{
						holder.ButtonA.Enabled = false;
						holder.ButtonB.Enabled = false;
						holder.ErrorImage.Visibility = ViewStates.Gone;
						holder.ProgressBarForButtonB.Visibility = ViewStates.Visible;
						fragment.HandleButtonBClick(mealRequestModelItem.Key, mealRequestModelItem.Status);
					}
				}
			}
		}
	}
}