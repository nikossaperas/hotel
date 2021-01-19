using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.RecyclerView.Widget;
using Firebase.Database;
using Microsoft.AppCenter.Crashes;
using Xamarin.Essentials;
using Plugin.SimpleAudioPlayer;
using System.IO;
using Framework.Common;
using Framework.Models;
using Google.Android.Material.FloatingActionButton;
using Google.Android.Material.Snackbar;
using Hotel.Droid.Adapters;
using Hotel.Droid.CustomViews;
using Hotel.Droid.Factories;
using Hotel.Droid.Helpers;
using Hotel.Droid.ViewHolders;
using Framework.Helpers;
using Hotel.Droid.Services;

namespace Hotel.Droid.Activities
{
	[Activity(ParentActivity = typeof(AdministrationActivity), WindowSoftInputMode = SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]

	public class TransferRequestsMonitorActivity : AbstractActivity
	{
		private RecyclerView transferRequestsItemsRecycler;
		private Query firebaseTransferRequestsQuery;
		private IChildEventListener firebaseTransferRequestsChildEventListener;
		private IValueEventListener firebaseCountTransferRequestsEventListener;
		private AndroidX.Fragment.App.DialogFragment transferRequestMonitorDialog;
		private TextView noItemsTextView;
		private ProgressBar transferRequestsProgress;
		private bool isInDetailsMode;
		private MarginItemDecoration itemDecoration;
		private FloatingActionButton detailsFab;
		private ISimpleAudioPlayer simpleAudioPlayer;

		private long MonitorLoadTime;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);

			SetContentView(Resource.Layout.activity_transfer_requests_monitor);

			//Keep Screen on
			Window?.AddFlags(WindowManagerFlags.KeepScreenOn);

			if (this.SupportActionBar == null)
				return;

			this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
			this.SupportActionBar.SetDisplayShowHomeEnabled(true);

			this.SupportActionBar.SetDisplayShowCustomEnabled(true);
			this.SupportActionBar.SetDisplayShowTitleEnabled(false);

			View titleBarView = LayoutInflater.From(this)?.Inflate(Resource.Layout.activity_title_bar, null);
			TextView titleBarTextView = titleBarView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);

			if (titleBarView == null || titleBarTextView == null)
				return;

			titleBarTextView.TextFormatted = UIHelper.GetSpannableWithFontForString(this, GetString(Resource.String.TransferRequestMonitor));
			this.SupportActionBar.CustomView = titleBarView;
		}

		private void GoToTransferInProgressDriverActivity(string requestKey)
		{
			//Navigate to the TransferRequestInProgress for the driver
			Intent transferInProgressActivityIntent = new Intent(Application.Context, typeof(TransferInProgressDriverActivity));
			transferInProgressActivityIntent.PutExtra("RequestKey", requestKey);

			StartActivity(transferInProgressActivityIntent);
		}

		public override bool OnOptionsItemSelected(IMenuItem item)
		{
			if (item.ItemId == Android.Resource.Id.Home)
			{
				OnBackPressed();
				return true;
			}
			else
			{
				return base.OnOptionsItemSelected(item);
			}
		}

		private void Init()
		{
			try
			{
				MonitorLoadTime = DroidUtils.GetCurrentUnixTimeInMilliseconds();

				if (simpleAudioPlayer == null)
				{
					simpleAudioPlayer = CrossSimpleAudioPlayer.CreateSimpleAudioPlayer();
					Stream beepStream = GetType().Assembly.GetManifestResourceStream("Hotel.Droid.Resources.beep.mp3");
					simpleAudioPlayer.Load(beepStream);
				}
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}


			this.transferRequestsItemsRecycler = FindViewById<RecyclerView>(Resource.Id.transfer_requests_monitor_recyclerView);
			this.detailsFab = FindViewById<FloatingActionButton>(Resource.Id.transfer_requests_monitor_details_fab);
			this.transferRequestsProgress = FindViewById<ProgressBar>(Resource.Id.transfer_requests_monitor_progress);
			this.noItemsTextView = FindViewById<TextView>(Resource.Id.transfer_requests_monitor_no_items_text);

			if (this.transferRequestsItemsRecycler == null || this.detailsFab == null ||
				this.transferRequestsProgress == null || this.noItemsTextView == null)
				return;

			this.transferRequestsItemsRecycler.SetLayoutManager(new LinearLayoutManager(this, LinearLayoutManager.Vertical, false));

			if (this.itemDecoration != null)
				this.transferRequestsItemsRecycler.RemoveItemDecoration(this.itemDecoration);

			this.itemDecoration = new MarginItemDecoration((int)Resources.GetDimension(Resource.Dimension.recycler_items_space));
			this.transferRequestsItemsRecycler.AddItemDecoration(itemDecoration);

			this.detailsFab.SetOnClickListener(new DetailsFabClickListener(this));
			this.detailsFab.BackgroundTintList = new Android.Content.Res.ColorStateList(UIHelper.GetStates(), new int[] { UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor() });

			//Show loader
			this.transferRequestsProgress.Visibility = ViewStates.Visible;

			this.transferRequestsItemsRecycler.SetAdapter(new TransferRequestsMonitorItemsAdapter(new List<TransferRequest>(), new TransferRequestMonitorItemClickListener(this.transferRequestsItemsRecycler, this), this.isInDetailsMode));

			//Connect to Firebase and get the models!
			if (firebaseTransferRequestsChildEventListener != null)
			{
				firebaseTransferRequestsQuery?.RemoveEventListener(firebaseTransferRequestsChildEventListener);
			}

			if (firebaseCountTransferRequestsEventListener != null)
			{
				firebaseTransferRequestsQuery?.RemoveEventListener(firebaseCountTransferRequestsEventListener);
			}

			if (firebaseTransferRequestsQuery == null)
			{
				firebaseTransferRequestsQuery = ServicesProvider.FirebaseClient.Instance
										.GetReference(Utils.GetCollectionName(Enums.HotelServices.Transfer)).OrderByChild("RequestTime");
			}

			firebaseTransferRequestsChildEventListener = new FirebaseTransferRequestChildEventListener(this);

			firebaseTransferRequestsQuery.AddChildEventListener(firebaseTransferRequestsChildEventListener);

			firebaseCountTransferRequestsEventListener = new FirebaseTransferRequestCountEventListener(this);

			firebaseTransferRequestsQuery.AddListenerForSingleValueEvent(firebaseCountTransferRequestsEventListener);
		}

		public void HandleDetailsClick()
		{
			this.isInDetailsMode = !this.isInDetailsMode;

			DisposeSubscriptions();
			
			Init();

			this.detailsFab.BackgroundTintList = this.isInDetailsMode ?
				new Android.Content.Res.ColorStateList(UIHelper.GetStates(), new int[] { Android.Graphics.Color.DarkGreen, Android.Graphics.Color.DarkGreen, Android.Graphics.Color.DarkGreen, Android.Graphics.Color.DarkGreen }) :
				new Android.Content.Res.ColorStateList(UIHelper.GetStates(), new int[] { UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor() });
		}

		public void HandleTransferRequestAdded(TransferRequest addedItem)
		{
			TransferRequestsMonitorItemsAdapter transferRequestsMonitorAdapter = this.transferRequestsItemsRecycler.GetAdapter() as TransferRequestsMonitorItemsAdapter;

			if (transferRequestsMonitorAdapter == null)
				return;

			if (this.isInDetailsMode)
			{
				transferRequestsMonitorAdapter.InsertModelItemOnTop(addedItem);
				transferRequestsMonitorAdapter.NotifyItemInserted(0);

				this.transferRequestsItemsRecycler.SmoothScrollToPosition(0);
			}
			else
			{
				if (addedItem.Status == Enums.TransferRequestStatus.Received ||
					addedItem.Status == Enums.TransferRequestStatus.Accepted ||
					addedItem.Status == Enums.TransferRequestStatus.Paid ||
					addedItem.Status == Enums.TransferRequestStatus.InProgress)
				{

					transferRequestsMonitorAdapter.InsertModelItemOnTop(addedItem);

					transferRequestsMonitorAdapter.NotifyItemInserted(0);

					this.transferRequestsItemsRecycler.SmoothScrollToPosition(0);

					if (addedItem.RequestTime > MonitorLoadTime)
					{
						simpleAudioPlayer.Play();
					}
				}
			}

			//Update UI if no items!
			if (transferRequestsMonitorAdapter.GetModel().Count > 0)
			{
				//Hide no items msg
				this.noItemsTextView.Visibility = ViewStates.Gone;
			}
		}

		public void HandleTransferRequestChanged(TransferRequest updatedItem)
		{
			TransferRequestsMonitorItemsAdapter transferRequestsMonitorAdapter = this.transferRequestsItemsRecycler.GetAdapter() as TransferRequestsMonitorItemsAdapter;
			
			if (transferRequestsMonitorAdapter == null)
				return;
			
			TransferRequest oldItem = transferRequestsMonitorAdapter.GetModel().FirstOrDefault(m => m.Key == updatedItem.Key);

			if (this.isInDetailsMode)
			{
				int oldItemIndex = transferRequestsMonitorAdapter.GetModel().IndexOf(oldItem);
				if (oldItemIndex != -1)
				{
					transferRequestsMonitorAdapter.NotifyItemChanged(oldItemIndex);
				}
			}
			else
			{
				if (oldItem != null && oldItem.Status != updatedItem.Status)
				{
					int oldItemIndex = transferRequestsMonitorAdapter.GetModel().IndexOf(oldItem);
					if (updatedItem.Status == Enums.TransferRequestStatus.InProgress)
					{
						transferRequestsMonitorAdapter.RemoveModelItem(oldItemIndex);
						transferRequestsMonitorAdapter.NotifyItemRemoved(oldItemIndex);

						//Check if the driver on the request is the current driver
						if (updatedItem.PartnerInstallationId == HotelApplication.Instance.InstallationId)
						{
							GoToTransferInProgressDriverActivity(updatedItem.Key);
						}
					}
					else if (updatedItem.Status == Enums.TransferRequestStatus.Completed ||
							 updatedItem.Status == Enums.TransferRequestStatus.Declined ||
							 updatedItem.Status == Enums.TransferRequestStatus.PaymentFailed ||
							 updatedItem.Status == Enums.TransferRequestStatus.Pending ||
							 updatedItem.Status == Enums.TransferRequestStatus.Unknown ||
							 updatedItem.Status == Enums.TransferRequestStatus.DriverCanceled ||
							 updatedItem.Status == Enums.TransferRequestStatus.UserCanceled)
					{
						transferRequestsMonitorAdapter.RemoveModelItem(oldItemIndex);
						transferRequestsMonitorAdapter.NotifyItemRemoved(oldItemIndex);
					}
					else if (updatedItem.Status == Enums.TransferRequestStatus.Accepted ||
							 updatedItem.Status == Enums.TransferRequestStatus.Paid)
					{
						transferRequestsMonitorAdapter.UpdateModelItem(oldItemIndex, updatedItem);
						transferRequestsMonitorAdapter.NotifyItemChanged(oldItemIndex);
					}
				}
			}

			//Update UI if no items!
			if (transferRequestsMonitorAdapter.GetModel().Count == 0)
			{
				//Show no items msg
				this.noItemsTextView.Visibility = ViewStates.Visible;
			}
		}

		public void HandleTransferRequestRemoved(string removedItemKey)
		{
			TransferRequestsMonitorItemsAdapter transferRequestsMonitorAdapter = this.transferRequestsItemsRecycler.GetAdapter() as TransferRequestsMonitorItemsAdapter;
			
			if (transferRequestsMonitorAdapter == null)
				return;
			
			TransferRequest oldItem = transferRequestsMonitorAdapter.GetModel().FirstOrDefault(m => m.Key == removedItemKey);

			if (oldItem != null)
			{
				int oldItemIndex = transferRequestsMonitorAdapter.GetModel().IndexOf(oldItem);
				transferRequestsMonitorAdapter.RemoveModelItem(oldItemIndex);
				transferRequestsMonitorAdapter.NotifyItemRemoved(oldItemIndex);
			}

			//Update UI if no items!
			if (transferRequestsMonitorAdapter.GetModel().Count == 0)
			{
				//Show no items msg
				this.noItemsTextView.Visibility = ViewStates.Visible;
			}
		}

		public void HandleCountTransferRequests(List<TransferRequest> models)
		{
			int modelsCount = default(int);

			if (this.isInDetailsMode)
			{
				modelsCount = models.Count;
			}
			else
			{
				modelsCount = models.Count(model =>
				   model.Status == Enums.TransferRequestStatus.Received ||
				   model.Status == Enums.TransferRequestStatus.Accepted ||
				   model.Status == Enums.TransferRequestStatus.Paid ||
				   model.Status == Enums.TransferRequestStatus.InProgress);
			}

			if (modelsCount == 0)
			{
				//Hide the loader				
				this.transferRequestsProgress.Visibility = ViewStates.Gone;

				//Show no items msg
				this.noItemsTextView.Visibility = ViewStates.Visible;
			}
			else
			{
				//Hide the loader
				this.transferRequestsProgress.Visibility = ViewStates.Gone;

				//Hide no items msg
				this.noItemsTextView.Visibility = ViewStates.Gone;
			}
		}

		private void DisposeSubscriptions()
		{
			if (firebaseTransferRequestsChildEventListener != null)
			{
				firebaseTransferRequestsQuery?.RemoveEventListener(firebaseTransferRequestsChildEventListener);
			}

			firebaseTransferRequestsChildEventListener = null;

			if (firebaseCountTransferRequestsEventListener != null)
			{
				firebaseTransferRequestsQuery?.RemoveEventListener(firebaseCountTransferRequestsEventListener);
			}

			firebaseCountTransferRequestsEventListener = null;

			firebaseTransferRequestsQuery = null;

			this.transferRequestMonitorDialog?.Dismiss();
			this.transferRequestMonitorDialog = null;

			this.simpleAudioPlayer?.Dispose();
			this.simpleAudioPlayer = null;
		}

		public void HandleButtonAClick(string keyItemClicked, Enums.TransferRequestStatus currentStatus)
		{
			if (currentStatus == Enums.TransferRequestStatus.Received)
			{
				//Decline clicked
				UpdateTransferRequestStatusTask updateStatusTask = new UpdateTransferRequestStatusTask(this, keyItemClicked, Enums.TransferRequestStatus.Declined);
				updateStatusTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
			}
			else if (currentStatus == Enums.TransferRequestStatus.InProgress)
			{
				//Cancel Clicked
				UpdateTransferRequestStatusTask updateStatusTask = new UpdateTransferRequestStatusTask(this, keyItemClicked, Enums.TransferRequestStatus.DriverCanceled);
				updateStatusTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
			}
		}

		public void HandleButtonBClick(string key, Enums.TransferRequestStatus currentStatus, string scheduleTime)
		{
			if (currentStatus == Enums.TransferRequestStatus.InProgress)
			{
				GoToTransferInProgressDriverActivity(key);
			}
			else
			{
				Enums.TransferRequestStatus? newStatus = null;
				if (currentStatus == Enums.TransferRequestStatus.Received)
				{
					//Accept Clicked
					newStatus = Enums.TransferRequestStatus.Accepted;
				}
				else if (currentStatus == Enums.TransferRequestStatus.Paid)
				{
					//Start Driving or OK Clicked
					if (string.IsNullOrEmpty(scheduleTime))
					{
						newStatus = Enums.TransferRequestStatus.InProgress;
					}
					else
					{
						newStatus = Enums.TransferRequestStatus.Pending;
					}
				}

				if (newStatus != null)
				{
					UpdateTransferRequestStatusTask updateStatusTask = new UpdateTransferRequestStatusTask(this, key, (Enums.TransferRequestStatus)newStatus);
					updateStatusTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
				}
				else
				{
					TransferRequestsMonitorItemsAdapter adapter = this.transferRequestsItemsRecycler.GetAdapter() as TransferRequestsMonitorItemsAdapter;
					if (adapter == null)
						return;

					TransferRequest transferRequestModelItem = adapter.GetModel().FirstOrDefault(m => m.Key == key);
					if (transferRequestModelItem != null)
					{
						int itemIndex = adapter.GetModel().IndexOf(transferRequestModelItem);

						if (itemIndex == -1)
							return;

						if (this.transferRequestsItemsRecycler.FindViewHolderForAdapterPosition(itemIndex) is
							TransferRequestsMonitorItemViewHolder holder)
						{
							holder.ProgressBarForButtonA.Visibility = ViewStates.Gone;
							holder.ProgressBarForButtonB.Visibility = ViewStates.Gone;
						}
					}
				}
			}
		}

		public void HandleButtonViewClick(string keyItemClicked)
		{
			TransferRequestsMonitorItemsAdapter transferRequestsMonitorAdapter = this.transferRequestsItemsRecycler.GetAdapter() as TransferRequestsMonitorItemsAdapter;

			TransferRequest modelItem = transferRequestsMonitorAdapter?.GetModel().FirstOrDefault(m => m.Key == keyItemClicked);
			if (modelItem != null)
			{
				this.transferRequestMonitorDialog?.Dismiss();
				this.transferRequestMonitorDialog = new MapDialogFragment(modelItem);
				this.transferRequestMonitorDialog.Show(this.SupportFragmentManager, "map_dialog");
			}
		}

		public void HandleButtonClickResponse(string key, bool failed)
		{
			TransferRequestsMonitorItemsAdapter transferRequestsMonitorAdapter = this.transferRequestsItemsRecycler.GetAdapter() as TransferRequestsMonitorItemsAdapter;
			if (transferRequestsMonitorAdapter == null)
				return;

			if (failed)
			{
				TransferRequest transferRequestModelItem = transferRequestsMonitorAdapter.GetModel().FirstOrDefault(m => m.Key == key);
				if (transferRequestModelItem != null)
				{
					int itemIndex = transferRequestsMonitorAdapter.GetModel().IndexOf(transferRequestModelItem);

					if (itemIndex == -1)
						return;

					if (this.transferRequestsItemsRecycler.FindViewHolderForAdapterPosition(itemIndex) is TransferRequestsMonitorItemViewHolder holder)
					{
						holder.ButtonA.Enabled = true;
						holder.ButtonB.Enabled = true;
						holder.ProgressBarForButtonA.Visibility = ViewStates.Gone;
						holder.ProgressBarForButtonB.Visibility = ViewStates.Gone;
						UIHelper.ShowSnackBar(this, GetString(Resource.String.general_error), Snackbar.LengthLong);
					}
				}
			}
			else
			{
				TransferRequest transferRequestModelItem = transferRequestsMonitorAdapter.GetModel().FirstOrDefault(m => m.Key == key);
				if (transferRequestModelItem != null)
				{
					int itemIndex = transferRequestsMonitorAdapter.GetModel().IndexOf(transferRequestModelItem);

					if (itemIndex == -1)
						return;

					if (this.transferRequestsItemsRecycler.FindViewHolderForAdapterPosition(itemIndex) is
						TransferRequestsMonitorItemViewHolder holder)
					{
						holder.ProgressBarForButtonA.Visibility = ViewStates.Gone;
						holder.ProgressBarForButtonB.Visibility = ViewStates.Gone;
					}
				}
			}
		}

		protected override void OnResume()
		{
			Init();
			base.OnResume();
		}

		protected override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		private class FirebaseTransferRequestChildEventListener : Java.Lang.Object, IChildEventListener
		{
			private WeakReference<TransferRequestsMonitorActivity> weakTransferRequestsMonitorActivity;

			public FirebaseTransferRequestChildEventListener(TransferRequestsMonitorActivity activity)
			{
				this.weakTransferRequestsMonitorActivity = new WeakReference<TransferRequestsMonitorActivity>(activity);
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnChildAdded(DataSnapshot snapshot, string previousChildName)
			{
				this.weakTransferRequestsMonitorActivity.TryGetTarget(out TransferRequestsMonitorActivity transferRequestsMonitorActivity);
				if (transferRequestsMonitorActivity != null)
				{
					TransferRequest transferRequest = null;
					if (snapshot?.Value != null)
					{
						string destinatinLat = snapshot.Child("DestinationLat").Value.ToString();
						string destinatinLng = snapshot.Child("DestinationLng").Value.ToString();
						string id = snapshot.Child("Id").Value.ToString();
						string installationId = snapshot.Child("InstallationId").Value.ToString();
						string pickUpLat = snapshot.Child("PickUpLat").Value.ToString();
						string pickUpLng = snapshot.Child("PickUpLng").Value.ToString();
						long requestTime = long.Parse(snapshot.Child("RequestTime").Value.ToString());
						string status = snapshot.Child("Status").Value.ToString();
						string scheduleTime = snapshot.Child("ScheduleTime").Value.ToString();
						string reservationCode = snapshot.Child("ReservationCode").Value.ToString();
						string partnerInstallationId = snapshot.Child("PartnerInstallationId").Value.ToString();
						string pickupAddress = snapshot.Child("PickUpAddress").Value.ToString();
						string destinationAddress = snapshot.Child("DestinationAddress").Value.ToString();
						string total = snapshot.Child("Total").Value.ToString();
						string userIdentifier = snapshot.Child("UserIdentifier").Value.ToString();
						string key = snapshot.Key;

						transferRequest = TransferRequestModelsFactory.FromFirebaseObject(id, installationId, pickUpLat, pickUpLng, destinatinLat, destinatinLng, requestTime, scheduleTime, reservationCode, status, pickupAddress, destinationAddress, total, partnerInstallationId, userIdentifier);
						transferRequest.Key = key;

						transferRequestsMonitorActivity.HandleTransferRequestAdded(transferRequest);
					}
				}
			}

			public void OnChildChanged(DataSnapshot snapshot, string previousChildName)
			{
				this.weakTransferRequestsMonitorActivity.TryGetTarget(out TransferRequestsMonitorActivity transferRequestsMonitorActivity);
				if (transferRequestsMonitorActivity != null)
				{
					if (snapshot?.Value != null)
					{
						string destinatinLat = snapshot.Child("DestinationLat").Value.ToString();
						string destinatinLng = snapshot.Child("DestinationLng").Value.ToString();
						string id = snapshot.Child("Id").Value.ToString();
						string installationId = snapshot.Child("InstallationId").Value.ToString();
						string pickUpLat = snapshot.Child("PickUpLat").Value.ToString();
						string pickUpLng = snapshot.Child("PickUpLng").Value.ToString();
						long requestTime = long.Parse(snapshot.Child("RequestTime").Value.ToString());
						string status = snapshot.Child("Status").Value.ToString();
						string scheduleTime = snapshot.Child("ScheduleTime").Value.ToString();
						string reservationCode = snapshot.Child("ReservationCode").Value.ToString();
						string partnerInstallationId = snapshot.Child("PartnerInstallationId").Value.ToString();
						string pickupAddress = snapshot.Child("PickUpAddress").Value.ToString();
						string destinationAddress = snapshot.Child("DestinationAddress").Value.ToString();
						string total = snapshot.Child("Total").Value.ToString();
						string userIdentifier = snapshot.Child("UserIdentifier").Value.ToString();
						string key = snapshot.Key;

						TransferRequest transferRequest = TransferRequestModelsFactory.FromFirebaseObject(id, installationId, pickUpLat, pickUpLng, destinatinLat, destinatinLng, requestTime, scheduleTime, reservationCode, status, pickupAddress, destinationAddress, total, partnerInstallationId, userIdentifier);
						transferRequest.Key = key;

						transferRequestsMonitorActivity.HandleTransferRequestChanged(transferRequest);
					}
				}
			}

			public void OnChildMoved(DataSnapshot snapshot, string previousChildName)
			{

			}

			public void OnChildRemoved(DataSnapshot snapshot)
			{
				this.weakTransferRequestsMonitorActivity.TryGetTarget(out TransferRequestsMonitorActivity transferRequestsMonitorActivity);
				if (transferRequestsMonitorActivity != null)
				{
					if (snapshot?.Value != null)
					{
						string key = snapshot.Key;
						transferRequestsMonitorActivity.HandleTransferRequestRemoved(key);
					}
				}
			}
		}

		private class FirebaseTransferRequestCountEventListener : Java.Lang.Object, IValueEventListener
		{
			private WeakReference<TransferRequestsMonitorActivity> weakTransferRequestsMonitorActivity;

			public FirebaseTransferRequestCountEventListener(TransferRequestsMonitorActivity activity)
			{
				this.weakTransferRequestsMonitorActivity = new WeakReference<TransferRequestsMonitorActivity>(activity);
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnDataChange(DataSnapshot snapshot)
			{
				this.weakTransferRequestsMonitorActivity.TryGetTarget(out TransferRequestsMonitorActivity transferRequestsMonitorActivity);
				if (transferRequestsMonitorActivity != null)
				{
					List<TransferRequest> transferRequestModels = new List<TransferRequest>();
					if (snapshot?.Value != null)
					{
						foreach (DataSnapshot childSnapshot in snapshot.Children.ToEnumerable())
						{
							string destinatinLat = childSnapshot.Child("DestinationLat").Value.ToString();
							string destinatinLng = childSnapshot.Child("DestinationLng").Value.ToString();
							string id = childSnapshot.Child("Id").Value.ToString();
							string installationId = childSnapshot.Child("InstallationId").Value.ToString();
							string pickUpLat = childSnapshot.Child("PickUpLat").Value.ToString();
							string pickUpLng = childSnapshot.Child("PickUpLng").Value.ToString();
							long requestTime = long.Parse(childSnapshot.Child("RequestTime").Value.ToString());
							string status = childSnapshot.Child("Status").Value.ToString();
							string scheduleTime = childSnapshot.Child("ScheduleTime").Value.ToString();
							string reservationCode = childSnapshot.Child("ReservationCode").Value.ToString();
							string partnerInstallationId = childSnapshot.Child("PartnerInstallationId").Value.ToString();
							string pickupAddress = childSnapshot.Child("PickUpAddress").Value.ToString();
							string destinationAddress = childSnapshot.Child("DestinationAddress").Value.ToString();
							string total = childSnapshot.Child("Total").Value.ToString();
							string userIdentifier = childSnapshot.Child("UserIdentifier").Value.ToString();

							TransferRequest model = TransferRequestModelsFactory.FromFirebaseObject(id, installationId, pickUpLat, pickUpLng, destinatinLat, destinatinLng, requestTime, scheduleTime, reservationCode, status, pickupAddress, destinationAddress, total, partnerInstallationId, userIdentifier);
							transferRequestModels.Add(model);
						}
					}
					transferRequestsMonitorActivity.HandleCountTransferRequests(transferRequestModels);
				}
			}
		}

		private class UpdateTransferRequestStatusTask : AsyncTask
		{
			private WeakReference<TransferRequestsMonitorActivity> weakTransferRequestMonotorActivity;
			private Enums.TransferRequestStatus newStatus;
			private string updateItemkey;
			private string resultResponse;

			public UpdateTransferRequestStatusTask(TransferRequestsMonitorActivity activity, string key, Enums.TransferRequestStatus status)
			{
				this.weakTransferRequestMonotorActivity = new WeakReference<TransferRequestsMonitorActivity>(activity);
				this.newStatus = status;
				this.updateItemkey = key;
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

				Func<Task> addTokensToHeader = async () =>
				{
					string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
					httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

					string firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();
					httpClient.DefaultRequestHeaders.Add("FirebaseUserToken", firebaseUserToken);
				};

				addTokensToHeader().Wait();

				string installationId = HotelApplication.Instance.InstallationId;

				Task<HttpResponseMessage> updateStatusTask = httpClient.GetAsync(Urls.GetTransferRequestStatusUpdateUrl(this.updateItemkey,((int)this.newStatus).ToString(),installationId));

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
				weakTransferRequestMonotorActivity.TryGetTarget(out TransferRequestsMonitorActivity activity);
				activity?.HandleButtonClickResponse(this.updateItemkey, string.IsNullOrEmpty(this.resultResponse));
			}
		}

		private class DetailsFabClickListener : Java.Lang.Object, View.IOnClickListener
		{
			private WeakReference<TransferRequestsMonitorActivity> weakActivity;

			public DetailsFabClickListener(TransferRequestsMonitorActivity activity)
			{
				this.weakActivity = new WeakReference<TransferRequestsMonitorActivity>(activity);
			}

			public void OnClick(View v)
			{
				this.weakActivity.TryGetTarget(out TransferRequestsMonitorActivity activity);
				activity?.HandleDetailsClick();
			}
		}
	}

	public class TransferRequestMonitorItemClickListener
	{
		private WeakReference<RecyclerView> weakTransferRequestMonitorRecycler;
		private WeakReference<TransferRequestsMonitorActivity> weakTransferRequestMonitorActivity;

		public TransferRequestMonitorItemClickListener(RecyclerView recycler, TransferRequestsMonitorActivity activity)
		{
			this.weakTransferRequestMonitorRecycler = new WeakReference<RecyclerView>(recycler);
			this.weakTransferRequestMonitorActivity = new WeakReference<TransferRequestsMonitorActivity>(activity);
		}

		public void OnClick(View senderView, View itemView)
		{
			weakTransferRequestMonitorRecycler.TryGetTarget(out RecyclerView recycler);
			weakTransferRequestMonitorActivity.TryGetTarget(out TransferRequestsMonitorActivity activity);

			if (recycler != null && activity != null)
			{
				int itemPosition = recycler.GetChildAdapterPosition(itemView);
				
				if (recycler.GetAdapter() is TransferRequestsMonitorItemsAdapter adapter && recycler.FindViewHolderForAdapterPosition(itemPosition) is TransferRequestsMonitorItemViewHolder holder)
				{
					TransferRequest transferRequestModelItem = adapter.GetModel().ElementAt(itemPosition);

					//View Image Clicked
					if (senderView.Id == Resource.Id.transfer_request_monitor_item_image)
					{
						activity.HandleButtonViewClick(transferRequestModelItem.Key);
					}
					//Button A Clicked
					else if (senderView.Id == Resource.Id.transfer_request_monitor_item_button_A)
					{
						holder.ButtonA.Enabled = false;
						holder.ButtonB.Enabled = false;
						holder.ErrorImage.Visibility = ViewStates.Gone;
						holder.ProgressBarForButtonA.Visibility = ViewStates.Visible;
						activity.HandleButtonAClick(transferRequestModelItem.Key, transferRequestModelItem.Status);
					}
					//Button B Clicked
					else if (senderView.Id == Resource.Id.transfer_request_monitor_item_button_B)
					{
						holder.ButtonA.Enabled = false;
						holder.ButtonB.Enabled = false;
						holder.ErrorImage.Visibility = ViewStates.Gone;
						holder.ProgressBarForButtonB.Visibility = ViewStates.Visible;
						activity.HandleButtonBClick(transferRequestModelItem.Key, transferRequestModelItem.Status, transferRequestModelItem.ScheduleTime);
					}
				}
			}
		}
	}
}