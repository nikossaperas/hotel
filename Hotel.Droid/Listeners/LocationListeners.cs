using System;
using Android.Gms.Location;
using Android.Locations;
using Android.OS;
using Android.Runtime;
using Hotel.Droid.Interfaces;

namespace Hotel.Droid.Listeners
{
	public class NetworkLocationListener : Java.Lang.Object, Android.Locations.ILocationListener
	{
		private WeakReference<ICurrentLocationListener> weakLocationListener;

		public NetworkLocationListener(ICurrentLocationListener locationListener)
		{
			this.weakLocationListener = new WeakReference<ICurrentLocationListener>(locationListener);
		}

		public void OnLocationChanged(Android.Locations.Location location)
		{
			this.weakLocationListener.TryGetTarget(out ICurrentLocationListener locationListener);
			if (locationListener != null && location != null)
			{
				locationListener.LocationUpdate(location);
			}
		}

		public void OnProviderDisabled(string provider)
		{

		}

		public void OnProviderEnabled(string provider)
		{

		}

		public void OnStatusChanged(string provider, [GeneratedEnum] Availability status, Bundle extras)
		{

		}
	}

	public class GPSLocationListener : Java.Lang.Object, Android.Locations.ILocationListener
	{
		private WeakReference<ICurrentLocationListener> weakLocationListener;

		public GPSLocationListener(ICurrentLocationListener locationListener)
		{
			this.weakLocationListener = new WeakReference<ICurrentLocationListener>(locationListener);
		}


		public void OnLocationChanged(Android.Locations.Location location)
		{
			this.weakLocationListener.TryGetTarget(out ICurrentLocationListener locationListener);
			if (locationListener != null && location != null)
			{
				locationListener.LocationUpdate(location);
			}
		}

		public void OnProviderDisabled(string provider)
		{

		}

		public void OnProviderEnabled(string provider)
		{

		}

		public void OnStatusChanged(string provider, [GeneratedEnum] Availability status, Bundle extras)
		{

		}
	}

	public class FusedLocationListener : LocationCallbackBase
	{
		private WeakReference<ICurrentLocationListener> weakLocationListener;

		public FusedLocationListener(ICurrentLocationListener locationListener)
		{
			this.weakLocationListener = new WeakReference<ICurrentLocationListener>(locationListener);
		}

		public override void OnLocationResult(LocationResult result)
		{
			if (result != null)
			{
				Location location = result.LastLocation;

				ICurrentLocationListener locationListener;
				this.weakLocationListener.TryGetTarget(out locationListener);
				if (locationListener != null && location != null)
				{
					locationListener.LocationUpdate(location);
				}
			}
			base.OnLocationResult(result);
		}
	}
}