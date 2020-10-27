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
using Hotel.Droid.Helpers;

namespace Hotel.Droid.Fragments
{
	public class HotelServicesFragment : Android.Support.V4.App.Fragment
	{
		private CardView HotelServicesCardView;

		private IDisposable SunbedClickObservable;
		private AppCompatImageView SunbedImageView;

		private IDisposable HotelShopClickObservable;
		private AppCompatImageView HotelShopImageView;

		private IDisposable EarlyCheckInClickObservable;
		private AppCompatImageView EarlyCheckInImageView;

		private IDisposable LateCheckOutClickObservable;
		private AppCompatImageView LateCheckOutImageView;

		private IDisposable BaggageClickObservable;
		private AppCompatImageView BaggageImageView;

		private IDisposable TransferRequestClickObservable;
		private AppCompatImageView TransferRequestImageView;
		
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

			this.SunbedImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_hotel_services_sunbed_request_ImageView);
			this.HotelShopImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_hotel_services_hotel_shop_request_ImageView);
			this.EarlyCheckInImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_hotel_services_early_check_in_requestImageView);
			this.LateCheckOutImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_hotel_services_late_check_out_request_ImageView);
			this.BaggageImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_hotel_services_baggage_request_ImageView);
			this.TransferRequestImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_hotel_services_transfer_request_ImageView);

			this.HotelServicesCardView = this.View.FindViewById<CardView>(Resource.Id.fragment_hotel_services_cardview);
			this.HotelServicesCardView.SetBackgroundResource(Resource.Drawable.card_view_border);
		}
		public void Init()
		{
			if (this.Activity is MainActivity mainActivity)
			{
				if (mainActivity.GetCurrentPage() == DroidPages.HotelServices)
				{
					SunbedClickObservable = SunbedClickObservable ?? Observable.FromEventPattern(
							handler => SunbedImageView.Click += handler,
							handler => SunbedImageView.Click -= handler)
						.Window(() =>
							Observable.Interval(
								TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
						.SelectMany(x => x.Take(1))
						.SubscribeOn(TaskPoolScheduler.Default)
						.ObserveOn(SynchronizationContext.Current)
						.Subscribe(onNext: (obj) =>
						{
							var breakfastInBedActivityIntent = new Intent(Application.Context, typeof(BreakfastInBedActivity));
							this.StartActivity(breakfastInBedActivityIntent);
						});


					HotelShopClickObservable = HotelShopClickObservable ?? Observable.FromEventPattern(
							handler => HotelShopImageView.Click += handler,
							handler => HotelShopImageView.Click -= handler)
						.Window(() =>
							Observable.Interval(
								TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
						.SelectMany(x => x.Take(1))
						.SubscribeOn(TaskPoolScheduler.Default)
						.ObserveOn(SynchronizationContext.Current)
						.Subscribe(onNext: (obj) =>
						{
							var breakfastInBedActivityIntent = new Intent(Application.Context, typeof(BreakfastInBedActivity));
							this.StartActivity(breakfastInBedActivityIntent);
						});


					EarlyCheckInClickObservable = EarlyCheckInClickObservable ?? Observable.FromEventPattern(
						handler => EarlyCheckInImageView.Click += handler,
						handler => EarlyCheckInImageView.Click -= handler)
					.Window(() =>
						Observable.Interval(
							TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
					.SelectMany(x => x.Take(1))
					.SubscribeOn(TaskPoolScheduler.Default)
					.ObserveOn(SynchronizationContext.Current)
					.Subscribe(onNext: (obj) =>
					{	
						var breakfastInBedActivityIntent = new Intent(Application.Context, typeof(EarlyCheckInLateCheckOutActivity));
						breakfastInBedActivityIntent.PutExtra("SelectedService", Enums.HotelServices.EarlyCheckIn.ToString());
						this.StartActivity(breakfastInBedActivityIntent);

					});


					LateCheckOutClickObservable = LateCheckOutClickObservable ?? Observable.FromEventPattern(
						handler => LateCheckOutImageView.Click += handler,
						handler => LateCheckOutImageView.Click -= handler)
					.Window(() =>
						Observable.Interval(
							TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
					.SelectMany(x => x.Take(1))
					.SubscribeOn(TaskPoolScheduler.Default)
					.ObserveOn(SynchronizationContext.Current)
					.Subscribe(onNext: (obj) =>
					{
						var breakfastInBedActivityIntent = new Intent(Application.Context, typeof(EarlyCheckInLateCheckOutActivity));
						breakfastInBedActivityIntent.PutExtra("SelectedService", Enums.HotelServices.LateCheckOut.ToString());
						this.StartActivity(breakfastInBedActivityIntent);
					});
						
					
					BaggageClickObservable = BaggageClickObservable ?? Observable.FromEventPattern(
						handler => BaggageImageView.Click += handler,
						handler => BaggageImageView.Click -= handler)
					.Window(() =>
						Observable.Interval(
							TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
					.SelectMany(x => x.Take(1))
					.SubscribeOn(TaskPoolScheduler.Default)
					.ObserveOn(SynchronizationContext.Current)
					.Subscribe(onNext: (obj) =>
					{
						var breakfastInBedActivityIntent = new Intent(Application.Context, typeof(BaggageRequestActivity));
						this.StartActivity(breakfastInBedActivityIntent);
					});


					TransferRequestClickObservable = TransferRequestClickObservable ?? Observable.FromEventPattern(
							handler => TransferRequestImageView.Click += handler,
							handler => TransferRequestImageView.Click -= handler)
						.Window(() =>
							Observable.Interval(
								TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
						.SelectMany(x => x.Take(1))
						.SubscribeOn(TaskPoolScheduler.Default)
						.ObserveOn(SynchronizationContext.Current)
						.Subscribe(onNext: (obj) =>
						{
							var transferRequestActivityIntent = new Intent(Application.Context, typeof(TransferRequestActivity));
							this.StartActivity(transferRequestActivityIntent);
						});
				}
			}
		}

		public void DisposeSubscriptions()
		{
			SunbedClickObservable?.Dispose();
			SunbedClickObservable = null;

			HotelShopClickObservable?.Dispose();
			HotelShopClickObservable = null;

			EarlyCheckInClickObservable?.Dispose();
			EarlyCheckInClickObservable = null;

			LateCheckOutClickObservable?.Dispose();
			LateCheckOutClickObservable = null;

			BaggageClickObservable?.Dispose();
			BaggageClickObservable = null;

			TransferRequestClickObservable?.Dispose();
			TransferRequestClickObservable = null;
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