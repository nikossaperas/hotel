using System;
using Android.Content;
using Android.OS;
using Android.Views;
using Android.App;
using AndroidX.AppCompat.Widget;
using AndroidX.CardView.Widget;
using Hotel.Droid.Activities;
using Framework.Common;
using Hotel.Droid.Services;
using Framework.Helpers;

namespace Hotel.Droid.Fragments
{
	public class ServicesFragment : AbstractFragment
	{
		//Room Services
		private CardView RoomServicesCardView;
		private AppCompatImageView doNotDisturbImageView;
		private AppCompatImageView breakfastInBedImageView;
		private AppCompatImageView wineImageView;
		private AppCompatImageView acOnDemandImageView;
		private AppCompatImageView amenitiesImageView;
		private AppCompatImageView mealRequestImageView;

		//Hotel Services
		private CardView HotelServicesCardView;
		private AppCompatImageView sunbedImageView;
		private AppCompatImageView hotelShopImageView;
		private AppCompatImageView earlyCheckInImageView;
		private AppCompatImageView lateCheckOutImageView;
		private AppCompatImageView baggageImageView;
		private AppCompatImageView transferRequestImageView;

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
			this.doNotDisturbImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_room_services_do_not_disturb_request_ImageView);
			this.mealRequestImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_room_services_meal_request_ImageView);
			this.breakfastInBedImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_room_services_breakfast_in_bed_request_ImageView);
			this.wineImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_room_services_wine_request_ImageView);
			this.acOnDemandImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_room_services_ac_on_demand_request_ImageView);
			this.amenitiesImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_room_services_amenities_request_ImageView);

			//Hotel Services
			this.sunbedImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_hotel_services_sunbed_request_ImageView);
			this.hotelShopImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_hotel_services_hotel_shop_request_ImageView);
			this.earlyCheckInImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_hotel_services_early_check_in_requestImageView);
			this.lateCheckOutImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_hotel_services_late_check_out_request_ImageView);
			this.baggageImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_hotel_services_baggage_request_ImageView);
			this.transferRequestImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_hotel_services_transfer_request_ImageView);

			if (this.doNotDisturbImageView == null || this.mealRequestImageView == null ||
				this.breakfastInBedImageView == null ||
				this.wineImageView == null || this.acOnDemandImageView == null || this.amenitiesImageView == null)
				return;

			if (this.sunbedImageView == null || this.hotelShopImageView == null ||
				this.earlyCheckInImageView == null || this.lateCheckOutImageView == null ||
				this.baggageImageView == null || this.transferRequestImageView == null)
				return;

			BindSubscriptions();
		}

		private void BindSubscriptions()
		{
			this.serviceClickRegulator = new ClickRegulator();

			//Room Services
			doNotDisturbImageView.Click += DoNotDisturbImageView_Click;
			breakfastInBedImageView.Click += BreakfastInBedImageView_Click;
			wineImageView.Click += WineImageView_Click;
			acOnDemandImageView.Click += AcOnDemandImageView_Click;
			amenitiesImageView.Click += AmenitiesImageView_Click;
			mealRequestImageView.Click += MealRequestImageView_Click;

			//Hotel Services
			sunbedImageView.Click += SunbedImageView_Click;
			hotelShopImageView.Click += HotelShopImageView_Click;
			earlyCheckInImageView.Click += EarlyCheckInImageView_Click;
			lateCheckOutImageView.Click += LateCheckOutImageView_Click;
			baggageImageView.Click += BaggageImageView_Click;
			transferRequestImageView.Click += TransferRequestImageView_Click;
		}

		private void DoNotDisturbImageView_Click(object sender, EventArgs e)
		{
			if (this.serviceClickRegulator.GetAndSet(nameof(ServicesFragment), preventOtherClicks: true))
				return;

			Intent doNotDisturbActivityIntent = new Intent(Application.Context, typeof(DoNotDisturbActivity));
			this.StartActivity(doNotDisturbActivityIntent);
		}

		private void BreakfastInBedImageView_Click(object sender, EventArgs e)
		{
			if (this.serviceClickRegulator.GetAndSet(nameof(ServicesFragment), preventOtherClicks: true))
				return;

			ServicesProvider.BreakfastRequestBasket.ClearBasket();
			Intent breakfastRequestActivityIntent = new Intent(Application.Context, typeof(BreakfastRequestActivity));
			this.StartActivity(breakfastRequestActivityIntent);
		}

		private void WineImageView_Click(object sender, EventArgs e)
		{
			if (this.serviceClickRegulator.GetAndSet(nameof(ServicesFragment), preventOtherClicks: true))
				return;

			Intent breakfastInBedActivityIntent = new Intent(Application.Context, typeof(ServiceNotImplementedActivity));
			this.StartActivity(breakfastInBedActivityIntent);
		}

		private void AcOnDemandImageView_Click(object sender, EventArgs e)
		{
			if (this.serviceClickRegulator.GetAndSet(nameof(ServicesFragment), preventOtherClicks: true))
				return;

			Intent breakfastInBedActivityIntent = new Intent(Application.Context, typeof(ServiceNotImplementedActivity));
			this.StartActivity(breakfastInBedActivityIntent);
		}

		private void AmenitiesImageView_Click(object sender, EventArgs e)
		{
			if (this.serviceClickRegulator.GetAndSet(nameof(ServicesFragment), preventOtherClicks: true))
				return;

			Intent amenitiesActivityIntent = new Intent(Application.Context, typeof(AmenitiesActivity));
			this.StartActivity(amenitiesActivityIntent);
		}

		private void MealRequestImageView_Click(object sender, EventArgs e)
		{
			if (this.serviceClickRegulator.GetAndSet(nameof(ServicesFragment), preventOtherClicks: true))
				return;

			ServicesProvider.MealRequestBasket.ClearBasket();
			Intent mealRequestActivityIntent = new Intent(Application.Context, typeof(MealRequestActivity));
			this.StartActivity(mealRequestActivityIntent);
		}

		private void SunbedImageView_Click(object sender, EventArgs e)
		{
			if (this.serviceClickRegulator.GetAndSet(nameof(ServicesFragment), preventOtherClicks: true))
				return;

			ServicesProvider.SunbedRequestBasket.ClearBasket();
			Intent breakfastInBedActivityIntent = new Intent(Application.Context, typeof(SunbedRequestActivity));
			this.StartActivity(breakfastInBedActivityIntent);
		}

		private void HotelShopImageView_Click(object sender, EventArgs e)
		{
			if (this.serviceClickRegulator.GetAndSet(nameof(ServicesFragment), preventOtherClicks: true))
				return;

			Intent breakfastInBedActivityIntent = new Intent(Application.Context, typeof(ServiceNotImplementedActivity));
			this.StartActivity(breakfastInBedActivityIntent);
		}

		private void EarlyCheckInImageView_Click(object sender, EventArgs e)
		{
			if (this.serviceClickRegulator.GetAndSet(nameof(ServicesFragment), preventOtherClicks: true))
				return;

			Intent earlyCheckInActivityIntent = new Intent(Application.Context, typeof(EarlyCheckInLateCheckOutActivity));
			earlyCheckInActivityIntent.PutExtra("SelectedService", Enums.HotelServices.EarlyCheckIn.ToString());
			this.StartActivity(earlyCheckInActivityIntent);
		}

		private void LateCheckOutImageView_Click(object sender, EventArgs e)
		{
			if (this.serviceClickRegulator.GetAndSet(nameof(ServicesFragment), preventOtherClicks: true))
				return;

			Intent lateCehckOutActivityIntent = new Intent(Application.Context, typeof(EarlyCheckInLateCheckOutActivity));
			lateCehckOutActivityIntent.PutExtra("SelectedService", Enums.HotelServices.LateCheckOut.ToString());
			this.StartActivity(lateCehckOutActivityIntent);
		}

		private void BaggageImageView_Click(object sender, EventArgs e)
		{
			if (this.serviceClickRegulator.GetAndSet(nameof(ServicesFragment), preventOtherClicks: true))
				return;

			Intent baggageActivityIntent = new Intent(Application.Context, typeof(BaggageRequestActivity));
			this.StartActivity(baggageActivityIntent);
		}

		private void TransferRequestImageView_Click(object sender, EventArgs e)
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
			doNotDisturbImageView.Click -= DoNotDisturbImageView_Click;
			breakfastInBedImageView.Click -= BreakfastInBedImageView_Click;
			wineImageView.Click -= WineImageView_Click;
			acOnDemandImageView.Click -= AcOnDemandImageView_Click;
			amenitiesImageView.Click -= AmenitiesImageView_Click;
			mealRequestImageView.Click -= MealRequestImageView_Click;

			//Hotel Services			
			sunbedImageView.Click -= SunbedImageView_Click;
			hotelShopImageView.Click -= HotelShopImageView_Click;
			earlyCheckInImageView.Click -= EarlyCheckInImageView_Click;
			lateCheckOutImageView.Click -= LateCheckOutImageView_Click;
			baggageImageView.Click -= BaggageImageView_Click;
			transferRequestImageView.Click -= TransferRequestImageView_Click;
		}
	}
}