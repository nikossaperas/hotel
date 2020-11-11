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
using Firebase.Database;
using Microsoft.AppCenter.Crashes;
using Xamarin.Essentials;
using Plugin.SimpleAudioPlayer;
using System.IO;
using AndroidX.RecyclerView.Widget;
using Framework.Common;
using Framework.Models;
using Google.Android.Material.FloatingActionButton;
using Google.Android.Material.Snackbar;
using Hotel.Droid.Adapters;
using Hotel.Droid.CustomViews;
using Hotel.Droid.Factories;
using Hotel.Droid.Helpers;
using Hotel.Droid.ViewHolders;

namespace Hotel.Droid.Activities
{
	[Activity(ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]

	public class TransferRequestsMonitorActivity : AbstractActivity
	{
		private RecyclerView TransferRequestsItemsRecycler;
		private Query FirebaseTransferRequestsQuery;
		private IChildEventListener FirebaseTransferRequestsChildEventListener;
		private IValueEventListener FirebaseCountTransferRequestsEventListener;
		private Android.Support.V4.App.DialogFragment TransferRequestMonitorDialog;
		private TextView NoItemsTextView;
		private ProgressBar TransferRequestsProgress;
		private bool IsInDetailsMode = false;
        private MarginItemDecoration itemDecoration;

		private FloatingActionButton DetailsFab { get; set; }

		private ISimpleAudioPlayer SimpleAudioPlayer;

		private long MonitorLoadTime;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);

			SetContentView(Resource.Layout.activity_transfer_requests_monitor);

			//Keep Screen on
			Window.AddFlags(WindowManagerFlags.KeepScreenOn);
						
			if (this.SupportActionBar != null)
			{
				this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
				this.SupportActionBar.SetDisplayShowHomeEnabled(true);

				this.SupportActionBar.SetDisplayShowCustomEnabled(true);
				this.SupportActionBar.SetDisplayShowTitleEnabled(false);

				View titleBarView = LayoutInflater.From(this).Inflate(Resource.Layout.activity_title_bar, null);
				titleBarView.FindViewById<TextView>(Resource.Id.activity_title_bar_textview).TextFormatted = UIHelper.GetSpannableWithFontForString(this, "Transfer Requests Monitor");
				this.SupportActionBar.CustomView = titleBarView;
			}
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

				if (SimpleAudioPlayer == null)
				{
					SimpleAudioPlayer = CrossSimpleAudioPlayer.CreateSimpleAudioPlayer();
					Stream beepStream = GetType().Assembly.GetManifestResourceStream("IlianthosHouses.Resources.beep.mp3");
					bool isSuccess = SimpleAudioPlayer.Load(beepStream);
				}
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}


			this.TransferRequestsItemsRecycler = FindViewById<RecyclerView>(Resource.Id.transfer_requests_monitor_recyclerView);
            this.TransferRequestsItemsRecycler.SetLayoutManager(new LinearLayoutManager(this, LinearLayoutManager.Vertical, false));

            if (this.itemDecoration != null)
                this.TransferRequestsItemsRecycler.RemoveItemDecoration(this.itemDecoration);

            this.itemDecoration = new MarginItemDecoration((int)Resources.GetDimension(Resource.Dimension.recycler_items_space));
            this.TransferRequestsItemsRecycler.AddItemDecoration(itemDecoration);

            this.TransferRequestsProgress = FindViewById<ProgressBar>(Resource.Id.transfer_requests_monitor_progress);
            this.NoItemsTextView = FindViewById<TextView>(Resource.Id.transfer_requests_monitor_no_items_text);

            this.DetailsFab = FindViewById<FloatingActionButton>(Resource.Id.transfer_requests_monitor_details_fab);
            this.DetailsFab.SetOnClickListener(new DetailsFabClickListener(this));
            this.DetailsFab.BackgroundTintList = new Android.Content.Res.ColorStateList(UIHelper.GetStates(), new int[] { UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor() });

            //Show loader
            this.TransferRequestsProgress.Visibility = ViewStates.Visible;

			this.TransferRequestsItemsRecycler.SetAdapter(new TransferRequestsMonitorItemsAdapter(new List<TransferRequest>(),new TransferRequestMonitorItemClickListener(this.TransferRequestsItemsRecycler, this),this.IsInDetailsMode));

			//Connect to Firebase and get the models!
			if (FirebaseTransferRequestsChildEventListener != null)
			{
				FirebaseTransferRequestsQuery?.RemoveEventListener(FirebaseTransferRequestsChildEventListener);
			}

			if (FirebaseCountTransferRequestsEventListener != null)
			{
				FirebaseTransferRequestsQuery?.RemoveEventListener(FirebaseCountTransferRequestsEventListener);
			}

			if (FirebaseTransferRequestsQuery == null)
			{
				FirebaseTransferRequestsQuery = ServicesProvider.FirebaseClient.Instance
										.GetReference("TransferRequests").OrderByChild("RequestTime");
			}

			FirebaseTransferRequestsChildEventListener = new FirebaseTransferRequestChildEventListener(this);

			FirebaseTransferRequestsQuery.AddChildEventListener(FirebaseTransferRequestsChildEventListener);

			FirebaseCountTransferRequestsEventListener = new FirebaseTransferRequestCountEventListener(this);

			FirebaseTransferRequestsQuery.AddListenerForSingleValueEvent(FirebaseCountTransferRequestsEventListener);
		}

		public void HandleDetailsClick()
		{
			this.IsInDetailsMode = !this.IsInDetailsMode;
			this.DetailsFab.BackgroundTintList = this.IsInDetailsMode ? 
				new Android.Content.Res.ColorStateList(UIHelper.GetStates(), new int[] { Android.Graphics.Color.DarkGreen, Android.Graphics.Color.DarkGreen, Android.Graphics.Color.DarkGreen, Android.Graphics.Color.DarkGreen }) :
				new Android.Content.Res.ColorStateList(UIHelper.GetStates(), new int[] { UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor() });

			Init();
		}

		public void HandleTransferRequestAdded(TransferRequest addedItem)
		{
			TransferRequestsMonitorItemsAdapter transferRequestsMonitorAdapter = this.TransferRequestsItemsRecycler.GetAdapter() as TransferRequestsMonitorItemsAdapter;

			if (this.IsInDetailsMode)
			{
				transferRequestsMonitorAdapter.InsertModelItemOnTop(addedItem);

				transferRequestsMonitorAdapter.NotifyItemInserted(0);

				this.TransferRequestsItemsRecycler.SmoothScrollToPosition(0);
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

					this.TransferRequestsItemsRecycler.SmoothScrollToPosition(0);
										
					if (addedItem.RequestTime > MonitorLoadTime)
					{
						SimpleAudioPlayer?.Play();
					}
				}
			}

			//Update UI if no items!
			if (transferRequestsMonitorAdapter.GetModel().Count > 0)
			{
				//Hide no items msg
				this.NoItemsTextView.Visibility = ViewStates.Gone;
			}
		}

		public void HandleTransferRequestChanged(TransferRequest updatedItem)
		{
			TransferRequestsMonitorItemsAdapter transferRequestsMonitorAdapter = this.TransferRequestsItemsRecycler.GetAdapter() as TransferRequestsMonitorItemsAdapter;
			TransferRequest oldItem = transferRequestsMonitorAdapter.GetModel().FirstOrDefault(m => m.Key == updatedItem.Key);

			if (this.IsInDetailsMode)
			{
				int oldItemIndex = transferRequestsMonitorAdapter.GetModel().IndexOf(oldItem);
				if (oldItemIndex!=-1)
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
						if (updatedItem.DriverInstallationId == HotelApplication.Instance.InstallationId)
						{
							GoToTransferInProgressDriverActivity(updatedItem.Key);
						}
					}
					else if (updatedItem.Status == Enums.TransferRequestStatus.Completed ||
					         updatedItem.Status == Enums.TransferRequestStatus.Declined ||
					         updatedItem.Status == Enums.TransferRequestStatus.PaymentFailed ||
					         updatedItem.Status == Enums.TransferRequestStatus.Pending ||
					         updatedItem.Status == Enums.TransferRequestStatus.Unknown ||
					         updatedItem.Status == Enums.TransferRequestStatus.DriverCanceled)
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
				this.NoItemsTextView.Visibility = ViewStates.Visible;
			}
		}

		public void HandleTransferRequestRemoved(string removedItemKey)
		{
			TransferRequestsMonitorItemsAdapter transferRequestsMonitorAdatper = this.TransferRequestsItemsRecycler.GetAdapter() as TransferRequestsMonitorItemsAdapter;
			TransferRequest oldItem = transferRequestsMonitorAdatper.GetModel().FirstOrDefault(m => m.Key == removedItemKey);

			if (oldItem != null)
			{
				int oldItemIndex = transferRequestsMonitorAdatper.GetModel().IndexOf(oldItem);
				transferRequestsMonitorAdatper.RemoveModelItem(oldItemIndex);
				transferRequestsMonitorAdatper.NotifyItemRemoved(oldItemIndex);
			}

			//Update UI if no items!
			if (transferRequestsMonitorAdatper.GetModel().Count == 0)
			{
				//Show no items msg
				this.NoItemsTextView.Visibility = ViewStates.Visible;
			}
		}

		public void HandleCountTransferRequests(List<TransferRequest> models)
		{
			int modelsCount = default(int);

			if (this.IsInDetailsMode)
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
				this.TransferRequestsProgress.Visibility = ViewStates.Gone;

				//Show no items msg
				this.NoItemsTextView.Visibility = ViewStates.Visible;
			}
			else
			{
				//Hide the loader
				this.TransferRequestsProgress.Visibility = ViewStates.Gone;

				//Hide no items msg
				this.NoItemsTextView.Visibility = ViewStates.Gone;
			}
		}

		private void DisposeSubscriptions()
		{
			if (FirebaseTransferRequestsChildEventListener != null)
			{
				FirebaseTransferRequestsQuery?.RemoveEventListener(FirebaseTransferRequestsChildEventListener);
			}

			FirebaseTransferRequestsChildEventListener = null;

			if (FirebaseCountTransferRequestsEventListener != null)
			{
				FirebaseTransferRequestsQuery?.RemoveEventListener(FirebaseCountTransferRequestsEventListener);
			}

			FirebaseCountTransferRequestsEventListener = null;

			FirebaseTransferRequestsQuery = null;

			this.TransferRequestMonitorDialog?.Dismiss();
			this.TransferRequestMonitorDialog = null;

			this.SimpleAudioPlayer?.Dispose();
			this.SimpleAudioPlayer = null;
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
					TransferRequestsMonitorItemsAdapter adapter = this.TransferRequestsItemsRecycler.GetAdapter() as TransferRequestsMonitorItemsAdapter;
					if (adapter == null)
						return;

					TransferRequest transferRequestModelItem = adapter.GetModel().FirstOrDefault(m => m.Key == key);
					if (transferRequestModelItem != null)
					{
						int itemIndex = adapter.GetModel().IndexOf(transferRequestModelItem);

						if (itemIndex == -1)
							return;

						if (this.TransferRequestsItemsRecycler.FindViewHolderForAdapterPosition(itemIndex) is 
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
			TransferRequestsMonitorItemsAdapter transferRequestsMonitorAdapter = this.TransferRequestsItemsRecycler.GetAdapter() as TransferRequestsMonitorItemsAdapter;
			TransferRequest modelItem = transferRequestsMonitorAdapter.GetModel().FirstOrDefault(m => m.Key == keyItemClicked);
			if (modelItem != null)
			{
				this.TransferRequestMonitorDialog?.Dismiss();
				this.TransferRequestMonitorDialog = new MapDialogFragment(modelItem);
				this.TransferRequestMonitorDialog.Show(this.SupportFragmentManager, "map_dialog");
			}
		}

		public void HandleButtonClickResponse(string key, bool failed)
		{
			TransferRequestsMonitorItemsAdapter adapter = this.TransferRequestsItemsRecycler.GetAdapter() as TransferRequestsMonitorItemsAdapter;
			if (adapter == null)
				return;

			if (failed)
			{
				TransferRequest transferRequestModelItem = adapter.GetModel().FirstOrDefault(m => m.Key == key);
				if (transferRequestModelItem != null)
				{
					int itemIndex = adapter.GetModel().IndexOf(transferRequestModelItem);

					if (itemIndex == -1)
						return;

					if (this.TransferRequestsItemsRecycler.FindViewHolderForAdapterPosition(itemIndex) is TransferRequestsMonitorItemViewHolder holder)
					{
						holder.ButtonA.Enabled = true;
						holder.ButtonB.Enabled = true;
						holder.ProgressBarForButtonA.Visibility = ViewStates.Gone;
						holder.ProgressBarForButtonB.Visibility = ViewStates.Gone;
						UIHelper.ShowSnackBar(this, "An error occured. Please try again", Snackbar.LengthLong);
					}
				}
			}
			else
			{
				TransferRequest transferRequestModelItem = adapter.GetModel().FirstOrDefault(m => m.Key == key);
				if (transferRequestModelItem != null)
				{
					int itemIndex = adapter.GetModel().IndexOf(transferRequestModelItem);

					if (itemIndex == -1)
						return;

					if (this.TransferRequestsItemsRecycler.FindViewHolderForAdapterPosition(itemIndex) is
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
			private WeakReference<TransferRequestsMonitorActivity> weekTransferRequestsMonitorActivity;

			public FirebaseTransferRequestChildEventListener(TransferRequestsMonitorActivity activity)
			{
				this.weekTransferRequestsMonitorActivity = new WeakReference<TransferRequestsMonitorActivity>(activity);
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnChildAdded(DataSnapshot snapshot, string previousChildName)
			{
				TransferRequestsMonitorActivity transferrequestsmonitoractivity;
				this.weekTransferRequestsMonitorActivity.TryGetTarget(out transferrequestsmonitoractivity);
				if (transferrequestsmonitoractivity != null)
				{
					TransferRequest transferRequest = null;
					if (snapshot != null && snapshot.Value != null)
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
						string driverInstallationId = snapshot.Child("DriverInstallationId").Value.ToString();
						string pickupAddress = snapshot.Child("PickUpAddress").Value.ToString();
						string destinationAddress = snapshot.Child("DestinationAddress").Value.ToString();
						string total = snapshot.Child("Total").Value.ToString();
						string userIdentifier = snapshot.Child("UserIdentifier").Value.ToString();
						string key = snapshot.Key;

						transferRequest = TransferRequestModelsFactory.FromFirebaseObject(id, installationId, pickUpLat, pickUpLng, destinatinLat, destinatinLng, requestTime, scheduleTime, reservationCode, status, pickupAddress, destinationAddress, total, driverInstallationId, userIdentifier);
						transferRequest.Key = key;

						transferrequestsmonitoractivity.HandleTransferRequestAdded(transferRequest);
					}
				}
			}

			public void OnChildChanged(DataSnapshot snapshot, string previousChildName)
			{
				TransferRequestsMonitorActivity transferrequestsmonitoractivity;
				this.weekTransferRequestsMonitorActivity.TryGetTarget(out transferrequestsmonitoractivity);
				if (transferrequestsmonitoractivity != null)
				{
					TransferRequest transferRequest = null;
					if (snapshot != null && snapshot.Value != null)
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
						string driverInstallationId = snapshot.Child("DriverInstallationId").Value.ToString();
						string pickupAddress = snapshot.Child("PickUpAddress").Value.ToString();
						string destinationAddress = snapshot.Child("DestinationAddress").Value.ToString();
						string total = snapshot.Child("Total").Value.ToString();
						string userIdentifier = snapshot.Child("UserIdentifier").Value.ToString();
						string key = snapshot.Key;

						transferRequest = TransferRequestModelsFactory.FromFirebaseObject(id, installationId, pickUpLat, pickUpLng, destinatinLat, destinatinLng, requestTime, scheduleTime, reservationCode, status, pickupAddress, destinationAddress, total, driverInstallationId,userIdentifier);
						transferRequest.Key = key;

						transferrequestsmonitoractivity.HandleTransferRequestChanged(transferRequest);
					}
				}
			}

			public void OnChildMoved(DataSnapshot snapshot, string previousChildName)
			{

			}

			public void OnChildRemoved(DataSnapshot snapshot)
			{
				this.weekTransferRequestsMonitorActivity.TryGetTarget(out TransferRequestsMonitorActivity transferrequestsmonitoractivity);
				if (transferrequestsmonitoractivity != null)
				{
					if (snapshot?.Value != null)
					{
						string key = snapshot.Key;
						transferrequestsmonitoractivity.HandleTransferRequestRemoved(key);
					}
				}
			}
		}

		private class FirebaseTransferRequestCountEventListener : Java.Lang.Object, IValueEventListener
		{
			private WeakReference<TransferRequestsMonitorActivity> weekTransferRequestsMonitorActivity;

			public FirebaseTransferRequestCountEventListener(TransferRequestsMonitorActivity activity)
			{
				this.weekTransferRequestsMonitorActivity = new WeakReference<TransferRequestsMonitorActivity>(activity);
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnDataChange(DataSnapshot snapshot)
			{
				TransferRequestsMonitorActivity activity;
				this.weekTransferRequestsMonitorActivity.TryGetTarget(out activity);
				if (activity != null)
				{
					List<TransferRequest> transferRequestModels = new List<TransferRequest>();					
					if (snapshot != null && snapshot.Value != null)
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
							string driverInstallationId = childSnapshot.Child("DriverInstallationId").Value.ToString();
							string pickupAddress = childSnapshot.Child("PickUpAddress").Value.ToString();
							string destinationAddress = childSnapshot.Child("DestinationAddress").Value.ToString();
							string total = childSnapshot.Child("Total").Value.ToString();
							string userIdentifier = childSnapshot.Child("UserIdentifier").Value.ToString();

							TransferRequest model = TransferRequestModelsFactory.FromFirebaseObject(id, installationId, pickUpLat, pickUpLng, destinatinLat, destinatinLng, requestTime, scheduleTime, reservationCode, status, pickupAddress, destinationAddress, total, driverInstallationId,userIdentifier);
							transferRequestModels.Add(model);
						}
					}
					activity.HandleCountTransferRequests(transferRequestModels);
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

				Task<HttpResponseMessage> updateStatusTask = httpClient.GetAsync($"https://www.IlianthosHouses.com/UpdateStatus/{this.updateItemkey}/{(int) this.newStatus}/{installationId}");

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

		private class DetailsFabClickListener:Java.Lang.Object, View.IOnClickListener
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
				TransferRequestsMonitorItemViewHolder holder = recycler.FindViewHolderForAdapterPosition(itemPosition) as TransferRequestsMonitorItemViewHolder;
				TransferRequestsMonitorItemsAdapter adapter = recycler.GetAdapter() as TransferRequestsMonitorItemsAdapter;

				if(adapter!=null && holder != null)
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