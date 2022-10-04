using System;
using System.Linq;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using Framework.Interfaces;
using Hotel.Integrated.Droid.Adapters;
using Hotel.Integrated.Droid.Fragments;
using Hotel.Integrated.Droid.ViewHolders;

namespace Hotel.Integrated.Droid.Listeners
{
	public class RequestedServiceItemClickListener
	{
		private WeakReference<RecyclerView> weakRequestedServicesRecycler;
		private WeakReference<RequestedServicesFragment> weakRequestedServicesFragment;

		public RequestedServiceItemClickListener(RecyclerView recycler, RequestedServicesFragment requestedServicesFragment)
		{
			this.weakRequestedServicesRecycler = new WeakReference<RecyclerView>(recycler);
			this.weakRequestedServicesFragment = new WeakReference<RequestedServicesFragment>(requestedServicesFragment);
		}

		public void OnClick(View senderView, View itemView)
		{
			weakRequestedServicesRecycler.TryGetTarget(out RecyclerView recycler);
			weakRequestedServicesFragment.TryGetTarget(out RequestedServicesFragment fragment);

			if (recycler != null && fragment != null)
			{
				int itemPosition = recycler.GetChildAdapterPosition(itemView);
				RequestedServicesAdapter adapter = recycler.GetAdapter() as RequestedServicesAdapter;
				RequestedServicesViewHolder holder = recycler.FindViewHolderForAdapterPosition(itemPosition) as RequestedServicesViewHolder;

				if (adapter != null && holder != null)
				{
					IRequestModel requestedServicesModelItem = adapter.GetModel().ElementAt(itemPosition);
					fragment.HandleButtonClick(senderView,requestedServicesModelItem.Key);
				}
			}
		}
	}
}