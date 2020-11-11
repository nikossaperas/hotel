using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Android.App;
using Android.Content;
using Android.Gms.Location;
using Android.Locations;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Firebase.Database;
using Framework.Common;
using Hotel.Droid.Activities;
using Hotel.Droid.Interfaces;
using Microsoft.AppCenter.Crashes;
using Object = Java.Lang.Object;

namespace Hotel.Droid.Helpers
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

	public class GetFusedLocationTask : AsyncTask
	{
		private WeakReference<ICurrentLocationListener> weakPartnersFragment;
		private Android.Locations.Location currentLocation;

		public GetFusedLocationTask(ICurrentLocationListener locationListener)
		{
			this.weakPartnersFragment = new WeakReference<ICurrentLocationListener>(locationListener);
		}

		protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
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

	public class UpdateTransferRequestStatusTask : AsyncTask
	{
		private WeakReference<ITransferInProgressActivity> weakActivity;
		private Enums.TransferRequestStatus newStatus;
		private string updateItemkey;
		private string resultResponse;
		private Enums.TransferInProgressMode mode;

		public UpdateTransferRequestStatusTask(ITransferInProgressActivity activity, string key, Enums.TransferRequestStatus status, Enums.TransferInProgressMode clientordrivermode)
		{
			this.weakActivity = new WeakReference<ITransferInProgressActivity>(activity);
			this.newStatus = status;
			this.updateItemkey = key;
			this.mode = clientordrivermode;
		}

		protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
		{
			HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

			Func<Task> addTokensToHeader = async () =>
			{
				string serverAPIToken = await Xamarin.Essentials.SecureStorage.GetAsync("ServerAPIToken");
				httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

				string firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();
				httpClient.DefaultRequestHeaders.Add("FirebaseUserToken", firebaseUserToken);
			};

			addTokensToHeader().Wait();

			Task<HttpResponseMessage> updateStatusTask = httpClient.GetAsync(string.Format("https://www.IlianthosHouses.com/UpdateStatus/{0}/{1}/{2}", this.updateItemkey, (int)this.newStatus, this.mode == Enums.TransferInProgressMode.Client ? "NaN" : HotelApplication.Instance.InstallationId));

			Func<Task> updateStatus = async () =>
			{
				HttpResponseMessage response = await updateStatusTask;
				this.resultResponse = await response.Content.ReadAsStringAsync();
			};

			try
			{
				updateStatus().Wait();
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
			return null;
		}

		protected override void OnPostExecute(Java.Lang.Object result)
		{
			weakActivity.TryGetTarget(out ITransferInProgressActivity activity);
			activity?.HandleStatusUpdate(this.newStatus, string.IsNullOrEmpty(this.resultResponse));
		}
	}

	public class FirebaseTransferRequestInProgressStatusChangeListener : Java.Lang.Object, IValueEventListener
	{
		private WeakReference<ITransferInProgressActivity> weakActivity;
		private string key;

		public FirebaseTransferRequestInProgressStatusChangeListener(ITransferInProgressActivity activity, string key)
		{
			this.weakActivity = new WeakReference<ITransferInProgressActivity>(activity);
			this.key = key;
		}

		public void OnCancelled(DatabaseError error)
		{

		}

		public void OnDataChange(DataSnapshot snapshot)
		{
			this.weakActivity.TryGetTarget(out ITransferInProgressActivity activity);
			activity?.HandleTransferRequestInProgressStatusChange(snapshot.Value.ToString(), this.key);
		}
	}

	public class FirebaseTransferRequestInProgressUpdateLocationPostTask : AsyncTask
	{
		private string transferInProgressKey;
		private string transferInProgressLocation;
		private Enums.TransferInProgressMode mode;

		public FirebaseTransferRequestInProgressUpdateLocationPostTask(string key, string location, Enums.TransferInProgressMode clientordrivermode)
		{
			this.transferInProgressKey = key;
			this.transferInProgressLocation = location;
			this.mode = clientordrivermode;
		}

		protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
		{
			try
			{
				DatabaseReference databaseReference = ServicesProvider.FirebaseClient.Instance.GetReference("TransferRequests").Child(this.transferInProgressKey);
				Dictionary<string, Object> updateData = new Dictionary<string, Java.Lang.Object>();
				updateData.Add(this.mode == Enums.TransferInProgressMode.Client ? "ClientLocation" : "DriverLocation", this.transferInProgressLocation);
				databaseReference.UpdateChildren(updateData);
				return null;
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
				return null;
			}
		}
	}

	public class FirebaseTransferRequestInProgressEventListener : Java.Lang.Object, IValueEventListener
	{
		private WeakReference<ITransferInProgressActivity> weekTransferInProgressActivity;
		private Enums.TransferInProgressMode mode;

		public FirebaseTransferRequestInProgressEventListener(ITransferInProgressActivity activity, Enums.TransferInProgressMode clientordrivermode)
		{
			this.weekTransferInProgressActivity = new WeakReference<ITransferInProgressActivity>(activity);
			this.mode = clientordrivermode;
		}

		public void OnCancelled(DatabaseError error)
		{

		}

		public void OnDataChange(DataSnapshot snapshot)
		{
			this.weekTransferInProgressActivity.TryGetTarget(out ITransferInProgressActivity activity);
			if (activity != null)
			{
				bool? inprogressTransferRequest = null;
				if (snapshot?.Value != null)
				{
					int status = int.Parse(snapshot.Value.ToString());
					if (this.mode == Enums.TransferInProgressMode.Client)
					{
						inprogressTransferRequest = (status == (int)Enums.TransferRequestStatus.Paid || status == (int)Enums.TransferRequestStatus.InProgress);
					}
					else
					{
						inprogressTransferRequest = status == (int)Enums.TransferRequestStatus.InProgress;
					}
				}

				activity.HandleCheckForInProgressTransferRequests(inprogressTransferRequest);
			}
		}
	}

	public class FirebaseTransferRequestInProgressLocationChangeEventListener : Java.Lang.Object, IValueEventListener
	{
		private WeakReference<ITransferInProgressActivity> weakActivity;

		public FirebaseTransferRequestInProgressLocationChangeEventListener(ITransferInProgressActivity activity)
		{
			this.weakActivity = new WeakReference<ITransferInProgressActivity>(activity);
		}

		public void OnCancelled(DatabaseError error)
		{

		}

		public void OnDataChange(DataSnapshot snapshot)
		{
			this.weakActivity.TryGetTarget(out ITransferInProgressActivity activity);
			if (activity != null && snapshot?.Value != null && !string.IsNullOrEmpty(snapshot.Value.ToString()))
			{
				activity.HandleTransferInProgressOtherLocationChange(snapshot.Value.ToString());
			}
		}
	}
}