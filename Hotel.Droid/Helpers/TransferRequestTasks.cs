using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Android.OS;
using Firebase.Database;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Hotel.Droid.Interfaces;
using Hotel.Droid.Services;
using Microsoft.AppCenter.Crashes;
using Object = Java.Lang.Object;

namespace Hotel.Droid.Helpers
{
	public class UpdateTransferRequestStatusTask : AsyncTask
	{
		private WeakReference<ITransferInProgressActivity> weakActivity;
		private Enums.TransferRequestStatus newStatus;
		private string updateItemkey;
		private bool resultResponse;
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
			
			Task<HttpResponseMessage> updateStatusTask = httpClient.GetAsync(Urls.GetTransferRequestStatusUpdateUrl(this.updateItemkey, ((int)this.newStatus).ToString(), this.mode == Enums.TransferInProgressMode.Client ? "NaN" : HotelApplication.Instance.InstallationId));

			Func<Task> updateStatus = async () =>
			{
				HttpResponseMessage response = await updateStatusTask;
				this.resultResponse = response.IsSuccessStatusCode;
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
			activity?.HandleStatusUpdate(this.newStatus, this.resultResponse);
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
				DatabaseReference databaseReference = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetFirebaseCollectionName<TransferInProgressRequest>()).Child(this.transferInProgressKey);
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
}