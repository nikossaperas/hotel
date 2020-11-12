using System;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using Android.App;
using Android.Content;
using Android.OS;
using Android.Support.V7.Widget;
using Android.Views;
using AndroidX.CardView.Widget;
using Framework.Common;
using Hotel.Droid.Activities;

namespace Hotel.Droid.Fragments
{
	public class HotelServicesFragment : Android.Support.V4.App.Fragment
	{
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

		public HotelServicesFragment()
		{
			// Required empty public constructor
		}
		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			return inflater.Inflate(Resource.Layout.fragment_hotel_services, container, false);
		}

		public override void OnViewCreated(View view, Bundle savedInstanceState)
		{
			base.OnViewCreated(view, savedInstanceState);

			this.sunbedImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_hotel_services_sunbed_request_ImageView);
			this.hotelShopImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_hotel_services_hotel_shop_request_ImageView);
			this.earlyCheckInImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_hotel_services_early_check_in_requestImageView);
			this.lateCheckOutImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_hotel_services_late_check_out_request_ImageView);
			this.baggageImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_hotel_services_baggage_request_ImageView);
			this.transferRequestImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_hotel_services_transfer_request_ImageView);

			this.HotelServicesCardView = this.View.FindViewById<CardView>(Resource.Id.fragment_hotel_services_cardview);
			this.HotelServicesCardView?.SetBackgroundResource(Resource.Drawable.card_view_border);
		}
		public void Init()
		{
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
					Intent breakfastInBedActivityIntent = new Intent(Application.Context, typeof(BreakfastInBedActivity));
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
					Intent breakfastInBedActivityIntent = new Intent(Application.Context, typeof(BreakfastInBedActivity));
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

		public void DisposeSubscriptions()
		{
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
	}
}