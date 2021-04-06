using System;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using Android.Content;
using Android.OS;
using Android.Views;
using Android.App;
using AndroidX.AppCompat.Widget;
using AndroidX.CardView.Widget;
using Hotel.Droid.Activities;
using Framework.Common;
using Hotel.Droid.Services;

namespace Hotel.Droid.Fragments
{
	public class ServicesFragment: AbstractFragment
	{
		//Room Services
		private CardView RoomServicesCardView;

		private IDisposable doNotDisturbClickObservable;
		private AppCompatImageView doNotDisturbImageView;

		private IDisposable breakfastInBedClickObservable;
		private AppCompatImageView breakfastInBedImageView;

		private IDisposable wineClickObservable;
		private AppCompatImageView wineImageView;

		private IDisposable acOnDemandClickObservable;
		private AppCompatImageView acOnDemandImageView;

		private IDisposable amenitiesClickObservable;
		private AppCompatImageView amenitiesImageView;

		private IDisposable mealRequestClickObservable;
		private AppCompatImageView mealRequestImageView;

		//Hotel Services
		private CardView HotelServicesCardView;

		private IDisposable sunbedClickObservable;
		private AppCompatImageView sunbedImageView;

		private IDisposable hotelShopClickObservable;
		private AppCompatImageView hotelShopImageView;

		private IDisposable earlyCheckInClickObservable;
		private AppCompatImageView earlyCheckInImageView;

		private IDisposable lateCheckOutClickObservable;
		private AppCompatImageView lateCheckOutImageView;

		private IDisposable baggageClickObservable;
		private AppCompatImageView baggageImageView;

		private IDisposable transferRequestClickObservable;
		private AppCompatImageView transferRequestImageView;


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

			if (this.doNotDisturbImageView == null || this.mealRequestImageView == null ||
			    this.breakfastInBedImageView == null ||
			    this.wineImageView == null || this.acOnDemandImageView == null || this.amenitiesImageView == null)
				return;

			doNotDisturbClickObservable = doNotDisturbClickObservable ?? Observable.FromEventPattern(
					handler => doNotDisturbImageView.Click += handler,
					handler => doNotDisturbImageView.Click -= handler)
				.Window(() =>
					Observable.Interval(
						TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) =>
				{
					Intent doNotDisturbActivityIntent = new Intent(Application.Context, typeof(DoNotDisturbActivity));
					this.StartActivity(doNotDisturbActivityIntent);
				});

			breakfastInBedClickObservable = breakfastInBedClickObservable ?? Observable.FromEventPattern(
					handler => breakfastInBedImageView.Click += handler,
					handler => breakfastInBedImageView.Click -= handler)
				.Window(() =>
					Observable.Interval(
						TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) =>
				{
					ServicesProvider.BreakfastRequestBasket.ClearBasket();

					Intent breakfastRequestActivityIntent = new Intent(Application.Context, typeof(BreakfastRequestActivity));
					this.StartActivity(breakfastRequestActivityIntent);
				});

			wineClickObservable = wineClickObservable ?? Observable.FromEventPattern(
					handler => wineImageView.Click += handler,
					handler => wineImageView.Click -= handler)
				.Window(() =>
					Observable.Interval(
						TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) =>
				{
					Intent breakfastInBedActivityIntent = new Intent(Application.Context, typeof(ServiceNotImplementedActivity));
					this.StartActivity(breakfastInBedActivityIntent);
				});

			acOnDemandClickObservable = acOnDemandClickObservable ?? Observable.FromEventPattern(
					handler => acOnDemandImageView.Click += handler,
					handler => acOnDemandImageView.Click -= handler)
				.Window(() =>
					Observable.Interval(
						TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) =>
				{
					Intent breakfastInBedActivityIntent = new Intent(Application.Context, typeof(ServiceNotImplementedActivity));
					this.StartActivity(breakfastInBedActivityIntent);
				});

			amenitiesClickObservable = amenitiesClickObservable ?? Observable.FromEventPattern(
					handler => amenitiesImageView.Click += handler,
					handler => amenitiesImageView.Click -= handler)
				.Window(() =>
					Observable.Interval(
						TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) =>
				{
					Intent amenitiesActivityIntent = new Intent(Application.Context, typeof(AmenitiesActivity));
					this.StartActivity(amenitiesActivityIntent);
				});


			mealRequestClickObservable = mealRequestClickObservable ?? Observable.FromEventPattern(
					handler => mealRequestImageView.Click += handler,
					handler => mealRequestImageView.Click -= handler)
				.Window(() =>
					Observable.Interval(
						TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) =>
				{
					ServicesProvider.MealRequestBasket.ClearBasket();

					Intent mealRequestActivityIntent = new Intent(Application.Context, typeof(MealRequestActivity));
					this.StartActivity(mealRequestActivityIntent);
				});

			//Hotel Services

			this.sunbedImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_hotel_services_sunbed_request_ImageView);
			this.hotelShopImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_hotel_services_hotel_shop_request_ImageView);
			this.earlyCheckInImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_hotel_services_early_check_in_requestImageView);
			this.lateCheckOutImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_hotel_services_late_check_out_request_ImageView);
			this.baggageImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_hotel_services_baggage_request_ImageView);
			this.transferRequestImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_hotel_services_transfer_request_ImageView);

			sunbedClickObservable = sunbedClickObservable ?? Observable.FromEventPattern(
					handler => sunbedImageView.Click += handler,
					handler => sunbedImageView.Click -= handler)
				.Window(() =>
					Observable.Interval(
						TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) =>
				{
					Intent breakfastInBedActivityIntent = new Intent(Application.Context, typeof(ServiceNotImplementedActivity));
					this.StartActivity(breakfastInBedActivityIntent);
				});


			hotelShopClickObservable = hotelShopClickObservable ?? Observable.FromEventPattern(
					handler => hotelShopImageView.Click += handler,
					handler => hotelShopImageView.Click -= handler)
				.Window(() =>
					Observable.Interval(
						TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) =>
				{
					Intent breakfastInBedActivityIntent = new Intent(Application.Context, typeof(ServiceNotImplementedActivity));
					this.StartActivity(breakfastInBedActivityIntent);
				});


			earlyCheckInClickObservable = earlyCheckInClickObservable ?? Observable.FromEventPattern(
				handler => earlyCheckInImageView.Click += handler,
				handler => earlyCheckInImageView.Click -= handler)
			.Window(() =>
				Observable.Interval(
					TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
			.SelectMany(x => x.Take(1))
			.SubscribeOn(TaskPoolScheduler.Default)
			.ObserveOn(SynchronizationContext.Current)
			.Subscribe(onNext: (obj) =>
			{
				Intent earlyCheckInActivityIntent = new Intent(Application.Context, typeof(EarlyCheckInLateCheckOutActivity));
				earlyCheckInActivityIntent.PutExtra("SelectedService", Enums.HotelServices.EarlyCheckIn.ToString());
				this.StartActivity(earlyCheckInActivityIntent);

			});


			lateCheckOutClickObservable = lateCheckOutClickObservable ?? Observable.FromEventPattern(
				handler => lateCheckOutImageView.Click += handler,
				handler => lateCheckOutImageView.Click -= handler)
			.Window(() =>
				Observable.Interval(
					TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
			.SelectMany(x => x.Take(1))
			.SubscribeOn(TaskPoolScheduler.Default)
			.ObserveOn(SynchronizationContext.Current)
			.Subscribe(onNext: (obj) =>
			{
				Intent lateCehckOutActivityIntent = new Intent(Application.Context, typeof(EarlyCheckInLateCheckOutActivity));
				lateCehckOutActivityIntent.PutExtra("SelectedService", Enums.HotelServices.LateCheckOut.ToString());
				this.StartActivity(lateCehckOutActivityIntent);
			});


			baggageClickObservable = baggageClickObservable ?? Observable.FromEventPattern(
				handler => baggageImageView.Click += handler,
				handler => baggageImageView.Click -= handler)
			.Window(() =>
				Observable.Interval(
					TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
			.SelectMany(x => x.Take(1))
			.SubscribeOn(TaskPoolScheduler.Default)
			.ObserveOn(SynchronizationContext.Current)
			.Subscribe(onNext: (obj) =>
			{
				Intent baggageActivityIntent = new Intent(Application.Context, typeof(BaggageRequestActivity));
				this.StartActivity(baggageActivityIntent);
			});


			transferRequestClickObservable = transferRequestClickObservable ?? Observable.FromEventPattern(
					handler => transferRequestImageView.Click += handler,
					handler => transferRequestImageView.Click -= handler)
				.Window(() =>
					Observable.Interval(
						TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) =>
				{
					Intent transferRequestActivityIntent = new Intent(Application.Context, typeof(TransferRequestActivity));
					this.StartActivity(transferRequestActivityIntent);
				});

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
			//Room Services
			mealRequestClickObservable?.Dispose();
			mealRequestClickObservable = null;

			doNotDisturbClickObservable?.Dispose();
			doNotDisturbClickObservable = null;

			breakfastInBedClickObservable?.Dispose();
			breakfastInBedClickObservable = null;

			wineClickObservable?.Dispose();
			wineClickObservable = null;

			acOnDemandClickObservable?.Dispose();
			acOnDemandClickObservable = null;

			amenitiesClickObservable?.Dispose();
			amenitiesClickObservable = null;


			//Hotel Services
			sunbedClickObservable?.Dispose();
			sunbedClickObservable = null;

			hotelShopClickObservable?.Dispose();
			hotelShopClickObservable = null;

			earlyCheckInClickObservable?.Dispose();
			earlyCheckInClickObservable = null;

			lateCheckOutClickObservable?.Dispose();
			lateCheckOutClickObservable = null;

			baggageClickObservable?.Dispose();
			baggageClickObservable = null;

			transferRequestClickObservable?.Dispose();
			transferRequestClickObservable = null;
		}
	}
}