using System;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using Android.App;
using Android.Content;
using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.ConstraintLayout.Widget;
using Hotel.Droid.Activities;
using Hotel.Droid.Helpers;
using Framework.Common;

namespace Hotel.Droid.Fragments
{
	public class InfoFragment : Android.Support.V4.App.Fragment
	{
		private IDisposable restaurantsClickObservable;
		private IDisposable museumsClickObservable;
		private IDisposable souvenirsClickObservable;
		private IDisposable transportationClickObservable;

		enum InfoOptions
		{
			Restaurants,
			Museums,
			Souvenirs,
			Transportation
		}

		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			return inflater.Inflate(Resource.Layout.fragment_info, container, false);
		}

		public void Init()
		{
			if (this.Activity is MainActivity mainActivity)
			{
				if (mainActivity.GetCurrentPage() == DroidPages.Info)
				{
					var infoExplanatoryText = this.View.FindViewById<TextView>(Resource.Id.fragment_info_explanatory_textview);
					infoExplanatoryText.TextFormatted = DroidUtils.FromHtml(GetString(Resource.String.Information));
					
					var restaurantsConstraint = this.View.FindViewById<ConstraintLayout>(Resource.Id.fragment_info_restaurants_constraint);

					restaurantsClickObservable?.Dispose();

					restaurantsClickObservable = Observable.FromEventPattern(
							handler => restaurantsConstraint.Click += handler,
							handler => restaurantsConstraint.Click -= handler)
                        .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
                        .SelectMany(x => x.Take(1))
                        .SubscribeOn(TaskPoolScheduler.Default)
                        .ObserveOn(SynchronizationContext.Current)
                        .Subscribe(onNext: (obj) => {
							GotToInfoActivity(InfoOptions.Restaurants);
						});


					var museumsConstraint = this.View.FindViewById<ConstraintLayout>(Resource.Id.fragment_info_museums_constraint);

					museumsClickObservable?.Dispose();

					museumsClickObservable = Observable.FromEventPattern(
							handler => museumsConstraint.Click += handler,
							handler => museumsConstraint.Click -= handler)
                        .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
                        .SelectMany(x => x.Take(1))
                        .SubscribeOn(TaskPoolScheduler.Default)
                        .ObserveOn(SynchronizationContext.Current)
                        .Subscribe(onNext: (obj) => {
							GotToInfoActivity(InfoOptions.Museums);
						});


					var souvenirsConstraint = this.View.FindViewById<ConstraintLayout>(Resource.Id.fragment_info_souvenirsandlocalproducts_constraint);

					souvenirsClickObservable?.Dispose();

					souvenirsClickObservable = Observable.FromEventPattern(
							handler => souvenirsConstraint.Click += handler,
							handler => souvenirsConstraint.Click -= handler)
                        .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
                        .SelectMany(x => x.Take(1))
                        .SubscribeOn(TaskPoolScheduler.Default)
                        .ObserveOn(SynchronizationContext.Current)
                        .Subscribe(onNext: (obj) => {
							GotToInfoActivity(InfoOptions.Souvenirs);
						});


					var transportationConstraint = this.View.FindViewById<ConstraintLayout>(Resource.Id.fragment_info_transportation_constraint);

					transportationClickObservable?.Dispose();

					transportationClickObservable = Observable.FromEventPattern(
							handler => transportationConstraint.Click += handler,
							handler => transportationConstraint.Click -= handler)
                        .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
                        .SelectMany(x => x.Take(1))
                        .SubscribeOn(TaskPoolScheduler.Default)
                        .ObserveOn(SynchronizationContext.Current)
                        .Subscribe(onNext: (obj) => {
							GotToInfoActivity(InfoOptions.Transportation);
						});
				}
			}
		}

		private void GotToInfoActivity(InfoOptions selection)
		{
			var infoActivityIntent = new Intent(Application.Context, typeof(InfoTypeActivity));
			infoActivityIntent.PutExtra("InfoOption", selection.ToString());
			this.Activity.StartActivity(infoActivityIntent);
		}

		public void DisposeSubscriptions()
		{
			restaurantsClickObservable?.Dispose();
			museumsClickObservable?.Dispose();
			souvenirsClickObservable?.Dispose();
			transportationClickObservable?.Dispose();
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