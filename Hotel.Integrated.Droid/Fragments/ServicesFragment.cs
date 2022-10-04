using System;
using Android.Content;
using Android.OS;
using Android.Views;
using Android.App;
using AndroidX.CardView.Widget;
using Hotel.Integrated.Droid.Activities;
using Framework.Common;
using Hotel.Integrated.Droid.Services;
using Framework.Helpers;
using AndroidX.ConstraintLayout.Widget;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Fragments
{
	public class ServicesFragment : AbstractFragment
	{
		//Room Services
		private CardView RoomServicesCardView;
		private ConstraintLayout doNotDisturbRequestConstaintLayout;
		private ConstraintLayout breakfastRequesteConstaintLayout;
		private ConstraintLayout wineRequesteConstaintLayout;
		private ConstraintLayout acOnDemandRequestConstraintLayout;
		private ConstraintLayout mealRequestConstraintLayout;
		private ConstraintLayout amenitiesRequestConstraintLayout;		

		//Hotel Services
		private CardView HotelServicesCardView;
		private ConstraintLayout sunbedRequestConstraintLayout;
		private ConstraintLayout hotelShopRequestConstraintLayout;
		private ConstraintLayout earlyCheckRequestInConstraintLayout;
		private ConstraintLayout lateCheckOutRequestConstraintLayout;
		private ConstraintLayout baggageRequestConstraintLayout;
		private ConstraintLayout transferRequestConstraintLayout;

		private ClickRegulator serviceClickRegulator;

		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			return inflater.Inflate(Resource.Layout.fragment_services, container, false);
		}

		public override void OnViewCreated(View view, Bundle savedInstanceState)
		{
			base.OnViewCreated(view, savedInstanceState);

			this.RoomServicesCardView = this.View.FindViewById<CardView>(Resource.Id.fragment_room_services_cardview);
			this.RoomServicesCardView?.SetBackgroundResource(Resource.Drawable.card_view_border);

			this.HotelServicesCardView = this.View.FindViewById<CardView>(Resource.Id.fragment_hotel_services_cardview);
			this.HotelServicesCardView?.SetBackgroundResource(Resource.Drawable.card_view_border);
		}

		public void Init()
		{
			//Room Services
			this.doNotDisturbRequestConstaintLayout = this.View.FindViewById<ConstraintLayout>(Resource.Id.fragment_room_services_do_not_disturb_request_constraint_layout);
			this.breakfastRequesteConstaintLayout = this.View.FindViewById<ConstraintLayout>(Resource.Id.fragment_room_services_breakfast_request_constraint_layout);
			this.wineRequesteConstaintLayout = this.View.FindViewById<ConstraintLayout>(Resource.Id.fragment_room_services_wine_request_constraint_layout);
			this.acOnDemandRequestConstraintLayout = this.View.FindViewById<ConstraintLayout>(Resource.Id.fragment_room_services_ac_on_demand_request_constraint_layout);
			this.mealRequestConstraintLayout = this.View.FindViewById<ConstraintLayout>(Resource.Id.fragment_room_services_meal_request_constraint_layout);			
			this.amenitiesRequestConstraintLayout = this.View.FindViewById<ConstraintLayout>(Resource.Id.fragment_room_services_amenities_request_constraint_layout);

			//Hotel Services
			this.sunbedRequestConstraintLayout = this.View.FindViewById<ConstraintLayout>(Resource.Id.fragment_room_services_sunbed_request_constraint_layout);
			this.hotelShopRequestConstraintLayout = this.View.FindViewById<ConstraintLayout>(Resource.Id.fragment_room_services_hotel_shop_request_constraint_layout);			
			this.earlyCheckRequestInConstraintLayout = this.View.FindViewById<ConstraintLayout>(Resource.Id.fragment_room_services_early_check_in_request_constraint_layout);
			this.lateCheckOutRequestConstraintLayout = this.View.FindViewById<ConstraintLayout>(Resource.Id.fragment_room_services_hotel_late_check_out_request_constraint_layout);
			this.baggageRequestConstraintLayout = this.View.FindViewById<ConstraintLayout>(Resource.Id.fragment_room_services_baggage_request_constraint_layout);
			this.transferRequestConstraintLayout = this.View.FindViewById<ConstraintLayout>(Resource.Id.fragment_room_services_hotel_transfer_request_constraint_layout);

			if (this.doNotDisturbRequestConstaintLayout == null || this.mealRequestConstraintLayout == null ||
				this.breakfastRequesteConstaintLayout == null ||
				this.wineRequesteConstaintLayout == null || this.acOnDemandRequestConstraintLayout == null || this.amenitiesRequestConstraintLayout == null)
				return;

			if (this.sunbedRequestConstraintLayout == null || this.hotelShopRequestConstraintLayout == null ||
				this.earlyCheckRequestInConstraintLayout == null || this.lateCheckOutRequestConstraintLayout == null ||
				this.baggageRequestConstraintLayout == null || this.transferRequestConstraintLayout == null)
				return;

			BindSubscriptions();
		}

		private void BindSubscriptions()
		{
			this.serviceClickRegulator = new ClickRegulator();

			//Room Services
			doNotDisturbRequestConstaintLayout.Click += DoNotDisturbRequest_Click;
			breakfastRequesteConstaintLayout.Click += BreakfastInBedRequest_Click;
			wineRequesteConstaintLayout.Click += WineRequest_Click;
			acOnDemandRequestConstraintLayout.Click += AcOnDemandRequest_Click;
			amenitiesRequestConstraintLayout.Click += AmenitiesRequest_Click;
			mealRequestConstraintLayout.Click += MealRequest_Click;

			//Hotel Services
			sunbedRequestConstraintLayout.Click += SunbedRequest_Click;
			hotelShopRequestConstraintLayout.Click += HotelShopRequest_Click;
			earlyCheckRequestInConstraintLayout.Click += EarlyCheckInRequest_Click;
			lateCheckOutRequestConstraintLayout.Click += LateCheckOutRequest_Click;
			baggageRequestConstraintLayout.Click += BaggageRequest_Click;
			transferRequestConstraintLayout.Click += TransferRequest_Click;
		}

		private void DoNotDisturbRequest_Click(object sender, EventArgs e)
		{
			if (this.serviceClickRegulator.GetAndSet(nameof(ServicesFragment), preventOtherClicks: true))
				return;

			Intent doNotDisturbActivityIntent = new Intent(Application.Context, typeof(DoNotDisturbActivity));
			this.StartActivity(doNotDisturbActivityIntent);
		}

		private void BreakfastInBedRequest_Click(object sender, EventArgs e)
		{
			if (this.serviceClickRegulator.GetAndSet(nameof(ServicesFragment), preventOtherClicks: true))
				return;

			ServicesProvider.BreakfastRequestBasket.ClearBasket();
			Intent breakfastRequestActivityIntent = new Intent(Application.Context, typeof(BreakfastRequestActivity));
			this.StartActivity(breakfastRequestActivityIntent);
		}

		private void WineRequest_Click(object sender, EventArgs e)
		{
			if (this.serviceClickRegulator.GetAndSet(nameof(ServicesFragment), preventOtherClicks: true))
				return;

			ServicesProvider.WineRequestBasket.ClearBasket();
			Intent breakfastInBedActivityIntent = new Intent(Application.Context, typeof(WineRequestActivity));
			this.StartActivity(breakfastInBedActivityIntent);
		}

		private void AcOnDemandRequest_Click(object sender, EventArgs e)
		{
			if (this.serviceClickRegulator.GetAndSet(nameof(ServicesFragment), preventOtherClicks: true))
				return;

			Intent breakfastInBedActivityIntent = new Intent(Application.Context, typeof(ACOnDemandActivity));
			this.StartActivity(breakfastInBedActivityIntent);
		}

		private void AmenitiesRequest_Click(object sender, EventArgs e)
		{
			if (this.serviceClickRegulator.GetAndSet(nameof(ServicesFragment), preventOtherClicks: true))
				return;

			Intent amenitiesActivityIntent = new Intent(Application.Context, typeof(AmenitiesActivity));
			this.StartActivity(amenitiesActivityIntent);
		}

		private void MealRequest_Click(object sender, EventArgs e)
		{
			if (this.serviceClickRegulator.GetAndSet(nameof(ServicesFragment), preventOtherClicks: true))
				return;

			ServicesProvider.MealRequestBasket.ClearBasket();
			ServicesProvider.MealRequestBasket.ResetMealMenu();

			Intent mealRequestActivityIntent = new Intent(Application.Context, typeof(MealRequestActivity));
			this.StartActivity(mealRequestActivityIntent);
		}

		private void SunbedRequest_Click(object sender, EventArgs e)
		{
			if (this.serviceClickRegulator.GetAndSet(nameof(ServicesFragment), preventOtherClicks: true))
				return;

			ServicesProvider.SunbedRequestBasket.ClearBasket();
			Intent breakfastInBedActivityIntent = new Intent(Application.Context, typeof(SunbedRequestActivity));
			this.StartActivity(breakfastInBedActivityIntent);
		}

		private void HotelShopRequest_Click(object sender, EventArgs e)
		{
			if (this.serviceClickRegulator.GetAndSet(nameof(ServicesFragment), preventOtherClicks: true))
				return;
						
			ServicesProvider.Cache.Clear(Enums.CacheItem.HotelShopProducts.ToString());

			Intent breakfastInBedActivityIntent = new Intent(Application.Context, typeof(HotelShopActivity));
			this.StartActivity(breakfastInBedActivityIntent);
		}

		private void EarlyCheckInRequest_Click(object sender, EventArgs e)
		{
			if (this.serviceClickRegulator.GetAndSet(nameof(ServicesFragment), preventOtherClicks: true))
				return;

			Intent earlyCheckInActivityIntent = new Intent(Application.Context, typeof(EarlyCheckInLateCheckOutActivity));
			earlyCheckInActivityIntent.PutExtra("SelectedService", Enums.HotelServices.EarlyCheckIn.ToString());
			this.StartActivity(earlyCheckInActivityIntent);
		}

		private void LateCheckOutRequest_Click(object sender, EventArgs e)
		{
			if (this.serviceClickRegulator.GetAndSet(nameof(ServicesFragment), preventOtherClicks: true))
				return;

			Intent lateCehckOutActivityIntent = new Intent(Application.Context, typeof(EarlyCheckInLateCheckOutActivity));
			lateCehckOutActivityIntent.PutExtra("SelectedService", Enums.HotelServices.LateCheckOut.ToString());
			this.StartActivity(lateCehckOutActivityIntent);
		}

		private void BaggageRequest_Click(object sender, EventArgs e)
		{
			if (this.serviceClickRegulator.GetAndSet(nameof(ServicesFragment), preventOtherClicks: true))
				return;

			Intent baggageActivityIntent = new Intent(Application.Context, typeof(BaggageRequestActivity));
			this.StartActivity(baggageActivityIntent);
		}

		private void TransferRequest_Click(object sender, EventArgs e)
		{
			if (this.serviceClickRegulator.GetAndSet(nameof(ServicesFragment), preventOtherClicks: true))
				return;

			Intent transferRequestActivityIntent = new Intent(Application.Context, typeof(TransferRequestActivity));
			this.StartActivity(transferRequestActivityIntent);
		}

		public override void OnResume()
		{
			Init();
			base.OnResume();
		}

		public override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		public void DisposeSubscriptions()
		{
			this.serviceClickRegulator?.Dispose();
			this.serviceClickRegulator = null;

			//Room Services
			doNotDisturbRequestConstaintLayout.Click -= DoNotDisturbRequest_Click;
			breakfastRequesteConstaintLayout.Click -= BreakfastInBedRequest_Click;
			wineRequesteConstaintLayout.Click -= WineRequest_Click;
			acOnDemandRequestConstraintLayout.Click -= AcOnDemandRequest_Click;
			amenitiesRequestConstraintLayout.Click -= AmenitiesRequest_Click;
			mealRequestConstraintLayout.Click -= MealRequest_Click;

			//Hotel Services			
			sunbedRequestConstraintLayout.Click -= SunbedRequest_Click;
			hotelShopRequestConstraintLayout.Click -= HotelShopRequest_Click;
			earlyCheckRequestInConstraintLayout.Click -= EarlyCheckInRequest_Click;
			lateCheckOutRequestConstraintLayout.Click -= LateCheckOutRequest_Click;
			baggageRequestConstraintLayout.Click -= BaggageRequest_Click;
			transferRequestConstraintLayout.Click -= TransferRequest_Click;
		}
	}
}