using System;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using Android.Content;
using Android.OS;
using Android.Views;
using Android.App;
using Android.Support.V7.Widget;
using AndroidX.CardView.Widget;
using Hotel.Droid.Activities;
using Hotel.Droid.Helpers;
using Framework.Common;
using Hotel.Droid.Services;

namespace Hotel.Droid.Fragments
{
	public class RoomServicesFragment : AbstractFragment
	{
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

		public RoomServicesFragment()
		{

		}

		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			return inflater.Inflate(Resource.Layout.fragment_room_services, container, false);
		}

		public override void OnViewCreated(View view, Bundle savedInstanceState)
		{
			base.OnViewCreated(view, savedInstanceState);
			
			this.RoomServicesCardView = this.View.FindViewById<CardView>(Resource.Id.fragment_room_services_cardview);
			this.RoomServicesCardView?.SetBackgroundResource(Resource.Drawable.card_view_border);
		}

		public void Init()
		{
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
					Intent breakfastInBedActivityIntent = new Intent(Application.Context, typeof(BreakfastInBedActivity));
					this.StartActivity(breakfastInBedActivityIntent);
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
					Intent breakfastInBedActivityIntent = new Intent(Application.Context, typeof(BreakfastInBedActivity));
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
					Intent breakfastInBedActivityIntent = new Intent(Application.Context, typeof(BreakfastInBedActivity));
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
		}
	}
}