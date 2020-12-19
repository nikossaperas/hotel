using System;
using Android.OS;
using Android.Views;
using Android.Widget;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using Framework.Common;

namespace Hotel.Droid.Fragments
{
	public class AccountFragment : AbstractFragment
	{
		private IDisposable verifyReservationClickObservable;
		private IDisposable requestedServicesClickObservable;
		private Button verifyReservationButton;
		private Button requestedServicesButton;

		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			return inflater.Inflate(Resource.Layout.fragment_account, container, false);
		}

		public void Init()
		{
			this.verifyReservationButton = this.View.FindViewById<Button>(Resource.Id.fragment_account_verify_reservation_button);
			this.requestedServicesButton = this.View.FindViewById<Button>(Resource.Id.fragment_account_requested_services_button);

			if (this.verifyReservationButton == null || this.requestedServicesButton == null)
				return;

			verifyReservationClickObservable?.Dispose();
			verifyReservationClickObservable = Observable.FromEventPattern(
					handler => verifyReservationButton.Click += handler,
					handler => verifyReservationButton.Click -= handler)
				.Window(() =>
					Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext:
					(obj) =>
					{
						this.verifyReservationButton.Selected = true;
						this.requestedServicesButton.Selected = false;
						SetSelectedFragment();
					});


			requestedServicesClickObservable?.Dispose();
			requestedServicesClickObservable = Observable.FromEventPattern(
					handler => requestedServicesButton.Click += handler,
					handler => requestedServicesButton.Click -= handler)
				.Window(() =>
					Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext:
					(obj) =>
					{
						this.verifyReservationButton.Selected = false;
						this.requestedServicesButton.Selected = true;
						SetSelectedFragment();
					});


			bool isRequestedServicesSelected = this.Activity.Intent?.GetBooleanExtra("accountIsRequestedServicesSelected", false) ?? false;

			if (isRequestedServicesSelected)
			{
				this.requestedServicesButton.Selected = true;
				this.verifyReservationButton.Selected = false;
				SetSelectedFragment();
			}
			else
			{
				this.requestedServicesButton.Selected = false;
				this.verifyReservationButton.Selected = true;
				SetSelectedFragment();
			}
		}

		public void DisposeSubscriptions()
		{
			if(this.ChildFragmentManager.BackStackEntryCount>0)
				this.ChildFragmentManager.PopBackStack();

			verifyReservationClickObservable?.Dispose();
			requestedServicesClickObservable?.Dispose();
		}

		private void SetSelectedFragment()
		{
			if (this.verifyReservationButton.Selected)
			{
				this.ChildFragmentManager.BeginTransaction().Replace(Resource.Id.fragment_account_container, new VerifyReservationFragment()).Commit();
			}
			else if (this.requestedServicesButton.Selected)
			{
				this.ChildFragmentManager.BeginTransaction().Replace(Resource.Id.fragment_account_container, new RequestedServicesFragment()).Commit();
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

		public override void OnSaveInstanceState(Bundle outState)
		{
			Bundle existingExtras = this.Activity.Intent?.Extras ?? new Bundle();
			existingExtras.PutBoolean("accountIsRequestedServicesSelected",this.requestedServicesButton.Selected);
			this.Activity.Intent?.PutExtras(existingExtras);
			base.OnSaveInstanceState(outState);
		}
	}
}