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
using System.Linq;
using Hotel.Droid.ViewHolders;
using Framework.Helpers;
using System.Threading.Tasks;
using Xamarin.Essentials;
using AndroidX.Core.Content;
using Android.Graphics;
using Android.Widget;
using Hotel.Droid.Helpers;

namespace Hotel.Droid.Adapters
{
	public class SunbedRequestsAdapter : RecyclerView.Adapter, IHotelAdapter
	{
		private List<SunbedRequest> ExistingSunbedRequests;
		private SunbedsConfiguration SunbedsConfiguration;

		public SunbedRequestsAdapter(List<SunbedRequest> existingSunbedRequests)
		{
			this.ExistingSunbedRequests = existingSunbedRequests;

			string hotelConfigurationModelJson = ServicesProvider.Cache.Get(Enums.CacheItem.HotelConfiguration.ToString());

			if (string.IsNullOrEmpty(hotelConfigurationModelJson))
				return;

			HotelConfiguration hotelConfiguration = JsonConvert.DeserializeObject<HotelConfiguration>(hotelConfigurationModelJson);
			this.SunbedsConfiguration = hotelConfiguration.SunbedsConfiguration;
		}

		public SunbedRequestsAdapter()
		{

		}

		public SunbedRequestsAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{

		}

		public void SetModel(List<SunbedRequest> existingSunbedRequests)
		{
			this.ExistingSunbedRequests = existingSunbedRequests;
		}

		public override int ItemCount
		{
			get
			{
				//TODO:Use the SunbedConfiguration from the Constructor instead
				string hotelConfigurationModelJson = ServicesProvider.Cache.Get(Enums.CacheItem.HotelConfiguration.ToString());
				if (string.IsNullOrEmpty(hotelConfigurationModelJson))
					return 0;

				HotelConfiguration hotelConfiguration = JsonConvert.DeserializeObject<HotelConfiguration>(hotelConfigurationModelJson);

				return hotelConfiguration.SunbedsConfiguration.Sunbeds.Count;
			}
		}

		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			if (holder is SunbedRequestReservableItemViewHolder sunbedRequestReservableItemViewHolder)
			{
				string sunbedNumber = Utils.GetSunbedNumber(position);
				//Sunbed Number
				sunbedRequestReservableItemViewHolder.SunbedNumberTextView.Text = sunbedNumber;
				ColorizeSunbedNumber(sunbedRequestReservableItemViewHolder.SunbedNumberTextView, sunbedNumber, true);

				// hotelConfiguration.SunbedsConfiguration.SunbedRequestTimeIntervals.Count
				IEnumerable<SunbedRequest> existingSunbedRequestsForSunbedNumber = this.ExistingSunbedRequests.Where(sr => sr.SunbedNumber == sunbedNumber);

				//Time Interval Image View based on existing Sunbed Reservations 
				string currentRoomNumber = Task.Run(async () => await SecureStorage.GetAsync("RoomNumber")).GetAwaiter().GetResult();

				//Zero Timeinterval Image View
				SunbedRequest existingSunbedRequestForZeroTimeInterval = existingSunbedRequestsForSunbedNumber.FirstOrDefault(sr => sr.TimeInterval == Enums.SunbedRequestTimeInterval.Zero);
				if (existingSunbedRequestForZeroTimeInterval != null)
				{
					//Check if the reservation RoomNumber is the current roomNumber					
					if (!string.IsNullOrEmpty(currentRoomNumber) && existingSunbedRequestForZeroTimeInterval.RoomNumber == int.Parse(currentRoomNumber))
					{
						sunbedRequestReservableItemViewHolder.ImageViewZero.Tag = Enums.SunbedReservationStatus.ReservedFromCurrentRoom.ToString();
						sunbedRequestReservableItemViewHolder.ImageViewZero.SetImageResource(Resource.Drawable.ic_menu_account);//sunbedReserved by Current Room
					}
					else
					{
						sunbedRequestReservableItemViewHolder.ImageViewZero.Tag = Enums.SunbedReservationStatus.NotReservable.ToString();
						sunbedRequestReservableItemViewHolder.ImageViewZero.SetImageResource(Resource.Drawable.reserved); //sunbedReserved by Other Room
					}
				}
				else
				{
					//check that the time has not passed
					TimeSpan currentTime = DroidUtils.GetCurrentLocalDateTime().TimeOfDay;
					TimeSpan sundebEndingTime = new TimeSpan((Enums.SunbedRequestTimeInterval.Zero.GetAttribute<Enums.TimeIntervalMetaData>() as Enums.TimeIntervalMetaData).EndingTime, 0, 0);
					bool todaySelected = !ServicesProvider.SunbedRequestBasket.GetTomorrowSelected();

					if (todaySelected && currentTime > sundebEndingTime)
					{
						sunbedRequestReservableItemViewHolder.ImageViewZero.Tag = null;
						sunbedRequestReservableItemViewHolder.ImageViewZero.SetImageDrawable(null);
					}
					else
					{
						//Check If it is already present on basket 
						var existsInBasket = ServicesProvider.SunbedRequestBasket.GetSunbedRequests().FirstOrDefault(r => r.SunbedNumber == sunbedNumber && r.TimeInterval == Enums.SunbedRequestTimeInterval.Zero);
						if (existsInBasket != null)
						{
							sunbedRequestReservableItemViewHolder.ImageViewZero.Tag = Enums.SunbedReservationStatus.Selected.ToString();
							sunbedRequestReservableItemViewHolder.ImageViewZero.SetImageResource(Resource.Drawable.selected); //sunbedSelected
						}
						else
						{
							sunbedRequestReservableItemViewHolder.ImageViewZero.Tag = Enums.SunbedReservationStatus.Reservable.ToString();
							sunbedRequestReservableItemViewHolder.ImageViewZero.SetImageResource(Resource.Drawable.reserve); //sunbedNotReserved
						}
					}
				}

				//One Timeinterval Image View
				SunbedRequest existingSunbedRequestForOneTimeInterval = existingSunbedRequestsForSunbedNumber.FirstOrDefault(sr => sr.TimeInterval == Enums.SunbedRequestTimeInterval.One);
				if (existingSunbedRequestForOneTimeInterval != null)
				{
					//Check if the reservation RoomNumber is the current roomNumber					
					if (!string.IsNullOrEmpty(currentRoomNumber) && existingSunbedRequestForOneTimeInterval.RoomNumber == int.Parse(currentRoomNumber))
					{
						sunbedRequestReservableItemViewHolder.ImageViewOne.Tag = Enums.SunbedReservationStatus.ReservedFromCurrentRoom.ToString();
						sunbedRequestReservableItemViewHolder.ImageViewOne.SetImageResource(Resource.Drawable.ic_menu_account);//sunbedReserved by Current Room
					}
					else
					{
						sunbedRequestReservableItemViewHolder.ImageViewOne.Tag = Enums.SunbedReservationStatus.NotReservable.ToString();
						sunbedRequestReservableItemViewHolder.ImageViewOne.SetImageResource(Resource.Drawable.reserved); //sunbedReserved by Other Room
					}
				}
				else
				{
					//check that the time has not passed
					TimeSpan currentTime = DroidUtils.GetCurrentLocalDateTime().TimeOfDay;
					TimeSpan sundebEndingTime = new TimeSpan((Enums.SunbedRequestTimeInterval.One.GetAttribute<Enums.TimeIntervalMetaData>() as Enums.TimeIntervalMetaData).EndingTime, 0, 0);
					bool todaySelected = !ServicesProvider.SunbedRequestBasket.GetTomorrowSelected();
					if (todaySelected && currentTime > sundebEndingTime)
					{
						sunbedRequestReservableItemViewHolder.ImageViewOne.Tag = null;
						sunbedRequestReservableItemViewHolder.ImageViewOne.SetImageDrawable(null);
					}
					else
					{
						//Check If it is already present on basket 
						var existsInBasket = ServicesProvider.SunbedRequestBasket.GetSunbedRequests().FirstOrDefault(r => r.SunbedNumber == sunbedNumber && r.TimeInterval == Enums.SunbedRequestTimeInterval.One);
						if (existsInBasket != null)
						{
							sunbedRequestReservableItemViewHolder.ImageViewOne.Tag = Enums.SunbedReservationStatus.Selected.ToString();
							sunbedRequestReservableItemViewHolder.ImageViewOne.SetImageResource(Resource.Drawable.selected); //sunbedSelected
						}
						else
						{
							sunbedRequestReservableItemViewHolder.ImageViewOne.Tag = Enums.SunbedReservationStatus.Reservable.ToString();
							sunbedRequestReservableItemViewHolder.ImageViewOne.SetImageResource(Resource.Drawable.reserve); //sunbedNotReserved
						}
					}
				}

				//Two Timeinterval Image View
				SunbedRequest existingSunbedRequestForTwoTimeInterval = existingSunbedRequestsForSunbedNumber.FirstOrDefault(sr => sr.TimeInterval == Enums.SunbedRequestTimeInterval.Two);
				if (existingSunbedRequestForTwoTimeInterval != null)
				{
					//Check if the reservation RoomNumber is the current roomNumber					
					if (!string.IsNullOrEmpty(currentRoomNumber) && existingSunbedRequestForTwoTimeInterval.RoomNumber == int.Parse(currentRoomNumber))
					{
						sunbedRequestReservableItemViewHolder.ImageViewTwo.Tag = Enums.SunbedReservationStatus.ReservedFromCurrentRoom.ToString();
						sunbedRequestReservableItemViewHolder.ImageViewTwo.SetImageResource(Resource.Drawable.ic_menu_account);//sunbedReserved by Current Room
					}
					else
					{
						sunbedRequestReservableItemViewHolder.ImageViewTwo.Tag = Enums.SunbedReservationStatus.NotReservable.ToString();
						sunbedRequestReservableItemViewHolder.ImageViewTwo.SetImageResource(Resource.Drawable.reserved); //sunbedReserved by Other Room
					}
				}
				else
				{

					//check that the time has not passed
					TimeSpan currentTime = DroidUtils.GetCurrentLocalDateTime().TimeOfDay;
					TimeSpan sundebEndingTime = new TimeSpan((Enums.SunbedRequestTimeInterval.Two.GetAttribute<Enums.TimeIntervalMetaData>() as Enums.TimeIntervalMetaData).EndingTime, 0, 0);
					bool todaySelected = !ServicesProvider.SunbedRequestBasket.GetTomorrowSelected();
					if (todaySelected && currentTime > sundebEndingTime)
					{
						sunbedRequestReservableItemViewHolder.ImageViewTwo.Tag = null;
						sunbedRequestReservableItemViewHolder.ImageViewTwo.SetImageDrawable(null);
					}
					else
					{
						//Check If it is already present on basket 
						var existsInBasket = ServicesProvider.SunbedRequestBasket.GetSunbedRequests().FirstOrDefault(r => r.SunbedNumber == sunbedNumber && r.TimeInterval == Enums.SunbedRequestTimeInterval.Two);
						if (existsInBasket != null)
						{
							sunbedRequestReservableItemViewHolder.ImageViewTwo.Tag = Enums.SunbedReservationStatus.Selected.ToString();
							sunbedRequestReservableItemViewHolder.ImageViewTwo.SetImageResource(Resource.Drawable.selected); //sunbedSelected
						}
						else
						{
							sunbedRequestReservableItemViewHolder.ImageViewTwo.Tag = Enums.SunbedReservationStatus.Reservable.ToString();
							sunbedRequestReservableItemViewHolder.ImageViewTwo.SetImageResource(Resource.Drawable.reserve); //sunbedNotReserved
						}
					}
				}

				//Three Timeinterval Image View
				SunbedRequest existingSunbedRequestForThreeTimeInterval = existingSunbedRequestsForSunbedNumber.FirstOrDefault(sr => sr.TimeInterval == Enums.SunbedRequestTimeInterval.Three);
				if (existingSunbedRequestForThreeTimeInterval != null)
				{
					//Check if the reservation RoomNumber is the current roomNumber					
					if (!string.IsNullOrEmpty(currentRoomNumber) && existingSunbedRequestForThreeTimeInterval.RoomNumber == int.Parse(currentRoomNumber))
					{
						sunbedRequestReservableItemViewHolder.ImageViewThree.Tag = Enums.SunbedReservationStatus.ReservedFromCurrentRoom.ToString();
						sunbedRequestReservableItemViewHolder.ImageViewThree.SetImageResource(Resource.Drawable.ic_menu_account);//sunbedReserved by Current Room
					}
					else
					{
						sunbedRequestReservableItemViewHolder.ImageViewThree.Tag = Enums.SunbedReservationStatus.NotReservable.ToString();
						sunbedRequestReservableItemViewHolder.ImageViewThree.SetImageResource(Resource.Drawable.reserved); //sunbedReserved by Other Room
					}
				}
				else
				{
					TimeSpan currentTime = DroidUtils.GetCurrentLocalDateTime().TimeOfDay;
					TimeSpan sundebEndingTime = new TimeSpan((Enums.SunbedRequestTimeInterval.Three.GetAttribute<Enums.TimeIntervalMetaData>() as Enums.TimeIntervalMetaData).EndingTime, 0, 0);
					bool todaySelected = !ServicesProvider.SunbedRequestBasket.GetTomorrowSelected();
					if (todaySelected && currentTime > sundebEndingTime)
					{
						sunbedRequestReservableItemViewHolder.ImageViewThree.Tag = null;
						sunbedRequestReservableItemViewHolder.ImageViewThree.SetImageDrawable(null);
					}
					else
					{
						//Check If it is already present on basket 
						var existsInBasket = ServicesProvider.SunbedRequestBasket.GetSunbedRequests().FirstOrDefault(r => r.SunbedNumber == sunbedNumber && r.TimeInterval == Enums.SunbedRequestTimeInterval.Three);
						if (existsInBasket != null)
						{
							sunbedRequestReservableItemViewHolder.ImageViewThree.Tag = Enums.SunbedReservationStatus.Selected.ToString();
							sunbedRequestReservableItemViewHolder.ImageViewThree.SetImageResource(Resource.Drawable.selected); //sunbedSelected
						}
						else
						{
							sunbedRequestReservableItemViewHolder.ImageViewThree.Tag = Enums.SunbedReservationStatus.Reservable.ToString();
							sunbedRequestReservableItemViewHolder.ImageViewThree.SetImageResource(Resource.Drawable.reserve); //sunbedNotReserved
						}
					}
				}

				sunbedRequestReservableItemViewHolder.BindSubscriptions();
			}
			else if (holder is SunbedRequestNonReservableItemViewHolder sunbedRequestNonReservableItemViewHolder)
			{
				string sunbedNumber = Utils.GetSunbedNumber(position);

				sunbedRequestNonReservableItemViewHolder.SunbedNumberTextView.Text = sunbedNumber;
				ColorizeSunbedNumber(sunbedRequestNonReservableItemViewHolder.SunbedNumberTextView, sunbedNumber, false);
			}
		}

		private void ColorizeSunbedNumber(TextView sunbedTextView, string sunbedNumber, bool reservable)
		{
			if (reservable)
			{
				//Reservable but reservations exists for this sunded 
				IEnumerable<SunbedRequest> existingSunbedRequestsForSunded = this.ExistingSunbedRequests.Where(sr => sr.SunbedNumber == sunbedNumber);
				if (existingSunbedRequestsForSunded.Any())
				{
					//No TimeIntervals available
					int timeIntervalsCount = Enum.GetNames(typeof(Enums.SunbedRequestTimeInterval)).Length;
					if (existingSunbedRequestsForSunded.Count() == timeIntervalsCount)
					{
						sunbedTextView.SetTextColor(new Color(ContextCompat.GetColor(sunbedTextView.Context, Resource.Color.colorRed)));
					}
					//Time intervals available
					else
					{
						sunbedTextView.SetTextColor(new Color(ContextCompat.GetColor(sunbedTextView.Context, Resource.Color.colorPrimaryDark)));
					}
				}
				//Reservable and no reservations exists for this sunded 
				else
				{
					sunbedTextView.SetTextColor(new Color(ContextCompat.GetColor(sunbedTextView.Context, Resource.Color.colorPrimaryDark)));
				}
			}
			else
			{
				sunbedTextView.SetTextColor(new Color(ContextCompat.GetColor(sunbedTextView.Context, Resource.Color.colorPrimaryLight)));
			}
		}

		public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType)
		{
			View itemView = LayoutInflater.From(parent.Context)?.Inflate(viewType, parent, false);
			switch (viewType)
			{
				case Resource.Layout.holder_sunbed_request_reservable_item:
					return new SunbedRequestReservableItemViewHolder(itemView);
				case Resource.Layout.holder_sunbed_request_non_reservable_item:
					return new SunbedRequestNonReservableItemViewHolder(itemView);
				default:
					return null;
			}
		}

		public override int GetItemViewType(int position)
		{
			SunbedConfiguration sunbedConfiguration = this.SunbedsConfiguration.Sunbeds.ElementAt(position);
			return sunbedConfiguration.IsReservable ? Resource.Layout.holder_sunbed_request_reservable_item : Resource.Layout.holder_sunbed_request_non_reservable_item;
		}

		public override void OnViewRecycled(Java.Lang.Object holder)
		{
			if (holder is SunbedRequestReservableItemViewHolder sunbedRequestReservableItemViewHolder)
				sunbedRequestReservableItemViewHolder.DisposeSubscriptions();

			base.OnViewRecycled(holder);
		}

		public void Destroy()
		{
			this.ExistingSunbedRequests = null;
			this.SunbedsConfiguration = null;
		}
	}
}