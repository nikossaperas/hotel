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

namespace Hotel.Droid.Fragments
{
	public class RoomServicesFragment : Android.Support.V4.App.Fragment
	{
		private CardView RoomServicesCardView;

		private IDisposable DoNotDisturbClickObservable;
		private AppCompatImageView DoNotDisturbImageView;

		private IDisposable BreakfastInBedClickObservable;
		private AppCompatImageView BreakfastInBedImageView;

		private IDisposable WineClickObservable;
		private AppCompatImageView WineImageView;

		private IDisposable ACOnDemandClickObservable;
		private AppCompatImageView ACOnDemandImageView;

		private IDisposable AmenitiesClickObservable;
		private AppCompatImageView AmenitiesImageView;

		private IDisposable MealRequestClickObservable;  
		private AppCompatImageView MealRequestImageView;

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

			this.DoNotDisturbImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_room_services_do_not_disturb_request_ImageView);
			this.MealRequestImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_room_services_meal_request_ImageView);
			this.BreakfastInBedImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_room_services_breakfast_in_bed_request_ImageView);
			this.WineImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_room_services_wine_request_ImageView);
			this.ACOnDemandImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_room_services_ac_on_demand_request_ImageView);
			this.AmenitiesImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.fragment_room_services_amenities_request_ImageView);


			this.RoomServicesCardView = this.View.FindViewById<CardView>(Resource.Id.fragment_room_services_cardview);
			this.RoomServicesCardView.SetBackgroundResource(Resource.Drawable.card_view_border);
		}

		public void Init()
		{
			if (this.Activity is MainActivity mainActivity)
			{
				if (mainActivity.GetCurrentPage() == DroidPages.RoomServices)
				{
					DoNotDisturbClickObservable = DoNotDisturbClickObservable ?? Observable.FromEventPattern(
							handler => DoNotDisturbImageView.Click += handler,
							handler => DoNotDisturbImageView.Click -= handler)
						.Window(() =>
							Observable.Interval(
								TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
						.SelectMany(x => x.Take(1))
						.SubscribeOn(TaskPoolScheduler.Default)
						.ObserveOn(SynchronizationContext.Current)
						.Subscribe(onNext: (obj) =>
						{
							var doNotDisturbActivityIntent = new Intent(Application.Context, typeof(DoNotDisturbActivity));
							this.StartActivity(doNotDisturbActivityIntent);
						});

					BreakfastInBedClickObservable = BreakfastInBedClickObservable ?? Observable.FromEventPattern(
							handler => BreakfastInBedImageView.Click += handler,
							handler => BreakfastInBedImageView.Click -= handler)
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


					WineClickObservable = WineClickObservable ?? Observable.FromEventPattern(
							handler => WineImageView.Click += handler,
							handler => WineImageView.Click -= handler)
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

					ACOnDemandClickObservable = ACOnDemandClickObservable ?? Observable.FromEventPattern(
							handler => ACOnDemandImageView.Click += handler,
							handler => ACOnDemandImageView.Click -= handler)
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

					AmenitiesClickObservable = AmenitiesClickObservable?? Observable.FromEventPattern(
							handler => AmenitiesImageView.Click += handler,
							handler => AmenitiesImageView.Click -= handler)
						.Window(() =>
							Observable.Interval(
								TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
						.SelectMany(x => x.Take(1))
						.SubscribeOn(TaskPoolScheduler.Default)
						.ObserveOn(SynchronizationContext.Current)
						.Subscribe(onNext: (obj) =>
						{
							var amenitiesActivityIntent = new Intent(Application.Context, typeof(AmenitiesActivity));
							this.StartActivity(amenitiesActivityIntent);
						});


					MealRequestClickObservable = MealRequestClickObservable ?? Observable.FromEventPattern(
							handler => MealRequestImageView.Click += handler,
							handler => MealRequestImageView.Click -= handler)
						.Window(() =>
							Observable.Interval(
								TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
						.SelectMany(x => x.Take(1))
						.SubscribeOn(TaskPoolScheduler.Default)
						.ObserveOn(SynchronizationContext.Current)
						.Subscribe(onNext: (obj) =>
						{
							ServicesProvider.MealRequestBasket.ClearBasket();

							var mealRequestActivityIntent = new Intent(Application.Context, typeof(MealRequestActivity));
							this.StartActivity(mealRequestActivityIntent);
						});
				}
			}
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
			MealRequestClickObservable?.Dispose();
			MealRequestClickObservable = null;

			DoNotDisturbClickObservable?.Dispose();
			DoNotDisturbClickObservable = null;

			BreakfastInBedClickObservable?.Dispose();
			BreakfastInBedClickObservable = null;

			WineClickObservable?.Dispose();
			WineClickObservable = null;

			ACOnDemandClickObservable?.Dispose();
			ACOnDemandClickObservable = null;

			AmenitiesClickObservable?.Dispose();
			AmenitiesClickObservable = null;
		}
	}
}