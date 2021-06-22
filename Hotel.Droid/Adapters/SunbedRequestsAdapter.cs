using Android.Runtime;
using System;
using System.Collections.Generic;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Hotel.Droid.Services;
using Framework.Common;
using Newtonsoft.Json;
using Hotel.Droid.Interfaces;

namespace Hotel.Droid.Adapters
{
	public class SunbedRequestsAdapter : RecyclerView.Adapter,IHotelAdapter
	{
		private List<SunbedRequest> ExistingSunbedRequests;
		private View.IOnClickListener ItemClickListener { get; set; }

		public SunbedRequestsAdapter(List<SunbedRequest> existingSunbedRequests)
		{
			this.ExistingSunbedRequests = existingSunbedRequests;

		}

		public SunbedRequestsAdapter()
		{

		}

		public SunbedRequestsAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{

		}

		public void SetItemClickListener(View.IOnClickListener clickListener)
		{
			this.ItemClickListener = clickListener;
		}

		public bool IsItemClickListenerSet()
		{
			return this.ItemClickListener != null;
		}

		public override int ItemCount
		{
			get
			{
				string hotelConfigurationModelJson = ServicesProvider.Cache.Get(Enums.CacheItem.HotelConfiguration.ToString());
				if (string.IsNullOrEmpty(hotelConfigurationModelJson))
					return 0;

				HotelConfiguration hotelConfiguration = JsonConvert.DeserializeObject<HotelConfiguration>(hotelConfigurationModelJson);

				return hotelConfiguration.SunbedsConfiguration.Sunbeds.Count;
			}
		}

		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			throw new NotImplementedException();
		}

		public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType)
		{
			throw new NotImplementedException();
		}

		public void Destroy()
		{
			this.ItemClickListener = null;
		}
	}
}