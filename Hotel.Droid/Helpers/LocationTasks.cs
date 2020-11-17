using System;
using System.Threading.Tasks;
using Android.Gms.Location;
using Android.OS;
using Hotel.Droid.Activities;
using Hotel.Droid.Interfaces;
using Microsoft.AppCenter.Crashes;
using Object = Java.Lang.Object;

namespace Hotel.Droid.Helpers
{
	public class GetFusedLocationTask : AsyncTask
	{
		private WeakReference<ICurrentLocationListener> weakPartnersFragment;
		private Android.Locations.Location currentLocation;

		public GetFusedLocationTask(ICurrentLocationListener locationListener)
		{
			this.weakPartnersFragment = new WeakReference<ICurrentLocationListener>(locationListener);
		}

		protected override Object DoInBackground(params Java.Lang.Object[] @params)
		{
			try
			{
				Func<Task> getLastKnownLocationAction = async () =>
				{
					this.weakPartnersFragment.TryGetTarget(out ICurrentLocationListener fragment);
					AbstractActivity currentActivity = HotelApplication.Instance.GetCurrentActivity();
					if (fragment != null && currentActivity != null)
					{
						FusedLocationProviderClient fusedLocationProviderClient = LocationServices.GetFusedLocationProviderClient(currentActivity);
						this.currentLocation = await fusedLocationProviderClient.GetLastLocationAsync();
					}
				};
				getLastKnownLocationAction().Wait();
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}

			return null;
		}

		protected override void OnPostExecute(Java.Lang.Object result)
		{
			this.weakPartnersFragment.TryGetTarget(out ICurrentLocationListener locationListener);
			if (locationListener != null && this.currentLocation != null)
			{
				locationListener.LocationUpdate(this.currentLocation);
			}
		}
	}
}