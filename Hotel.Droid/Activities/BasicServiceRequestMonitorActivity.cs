using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Android.App;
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
using Hotel.Droid.Helpers;
using Hotel.Droid.ViewHolders;

namespace Hotel.Droid.Activities
{
	[Activity(Label = "Basic Service Requests Monitor", ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class BasicServiceRequestMonitorActivity : AbstractActivity
	{
		private string ServiceName { get; set; }
		private Enums.RoomServices? RoomServices { get; set; }
		private Enums.HotelServices? HotelServices { get; set; }
		
		private RecyclerView BasicServiceRequestsItemsRecycler;
		private Query FirebaseBasicServiceRequestsQuery;
		private IChildEventListener FirebaseBasicServiceRequestsChildEventListener;
		private IValueEventListener FirebaseCountBasicServiceRequestsEventListener;
		private Android.Support.V4.App.DialogFragment BasicServiceRequestMonitorDialog;
		private TextView NoItemsTextView;
		private ProgressBar BasicServiceRequestsProgress;
		private bool IsInDetailsMode = false;
		private MarginItemDecoration itemDecoration;
		private FloatingActionButton DetailsFab { get; set; }

		private ISimpleAudioPlayer SimpleAudioPlayer;

		private long MonitorLoadTime;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);

			SetContentView(Resource.Layout.activity_basic_service_request_monitor);

			//Keep Screen on
			Window.AddFlags(WindowManagerFlags.KeepScreenOn);

			if (this.SupportActionBar != null)
			{
				this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
				this.SupportActionBar.SetDisplayShowHomeEnabled(true);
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
			catch(Exception ex)
			{
				Crashes.TrackError(ex);
			}

			this.ServiceName = this.Intent.GetStringExtra(nameof(ServiceName));

			if (string.IsNullOrEmpty(this.ServiceName))
				Finish();

			if (Enum.TryParse(typeof(Enums.RoomServices), this.ServiceName, out object roomServices))
				this.RoomServices = (Enums.RoomServices)roomServices;

			if (Enum.TryParse(typeof(Enums.HotelServices), this.ServiceName, out object hotelServices))
				this.HotelServices = (Enums.HotelServices)hotelServices;

			SetPageTitle();


			this.BasicServiceRequestsItemsRecycler = this.FindViewById<RecyclerView>(Resource.Id.basic_service_requests_monitor_recyclerView);
			this.BasicServiceRequestsItemsRecycler.SetLayoutManager(new LinearLayoutManager(this, LinearLayoutManager.Vertical, false));

			if (this.itemDecoration != null)
				this.BasicServiceRequestsItemsRecycler.RemoveItemDecoration(this.itemDecoration);

			this.itemDecoration = new MarginItemDecoration((int)Resources.GetDimension(Resource.Dimension.recycler_items_space));
			this.BasicServiceRequestsItemsRecycler.AddItemDecoration(itemDecoration);

			this.BasicServiceRequestsProgress = this.FindViewById<ProgressBar>(Resource.Id.basic_service_requests_monitor_progress);
			this.NoItemsTextView = this.FindViewById<TextView>(Resource.Id.basic_service_requests_monitor_no_items_text);

			this.DetailsFab = this.FindViewById<FloatingActionButton>(Resource.Id.basic_service_requests_monitor_details_fab);
			this.DetailsFab.SetOnClickListener(new DetailsFabClickListener(this));
			this.DetailsFab.BackgroundTintList = new Android.Content.Res.ColorStateList(UIHelper.GetStates(), new int[] { UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor() });

			//Show loader
			this.BasicServiceRequestsProgress.Visibility = ViewStates.Visible;

			this.BasicServiceRequestsItemsRecycler.SetAdapter(new BasicServiceRequestsMonitorItemsAdapter(new List<BasicServiceRequest>(), new BasicServiceRequestMonitorItemClickListener(this.BasicServiceRequestsItemsRecycler, this), this.IsInDetailsMode,this.ServiceName));

			//Connect to Firebase and get the models!
			if (FirebaseBasicServiceRequestsChildEventListener != null)
			{
				FirebaseBasicServiceRequestsQuery?.RemoveEventListener(FirebaseBasicServiceRequestsChildEventListener);
			}

			if (FirebaseCountBasicServiceRequestsEventListener != null)
			{
				FirebaseBasicServiceRequestsQuery?.RemoveEventListener(FirebaseCountBasicServiceRequestsEventListener);
			}

			if (FirebaseBasicServiceRequestsQuery == null)
			{
				FirebaseBasicServiceRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference($"{this.ServiceName}Requests").OrderByChild("RequestTime");
			}

			FirebaseBasicServiceRequestsChildEventListener = new FirebaseBasicServiceRequestChildEventListener(this);

			FirebaseBasicServiceRequestsQuery.AddChildEventListener(FirebaseBasicServiceRequestsChildEventListener);

			FirebaseCountBasicServiceRequestsEventListener = new FirebaseBasicServiceRequestCountEventListener(this);

			FirebaseBasicServiceRequestsQuery.AddListenerForSingleValueEvent(FirebaseCountBasicServiceRequestsEventListener);
		}

		private void SetPageTitle()
		{
			if (this.SupportActionBar != null)
			{
				string pageTitle = string.Empty;
				if (this.RoomServices != null)
				{
					pageTitle = DroidUtils.GetRoomServicePageTitle((Enums.RoomServices)this.RoomServices);
				}
				else if (this.HotelServices != null)
				{
					pageTitle = DroidUtils.GetHotelServicePageTitle((Enums.HotelServices)this.HotelServices);
				}

				this.SupportActionBar.TitleFormatted = UIHelper.GetSpannableWithFontForString(this, pageTitle);
			}
		}

		private void DisposeSubscriptions()
		{
			if (FirebaseBasicServiceRequestsChildEventListener != null)
			{
				FirebaseBasicServiceRequestsQuery?.RemoveEventListener(FirebaseBasicServiceRequestsChildEventListener);
			}

			FirebaseBasicServiceRequestsChildEventListener = null;

			if (FirebaseCountBasicServiceRequestsEventListener != null)
			{
				FirebaseBasicServiceRequestsQuery?.RemoveEventListener(FirebaseCountBasicServiceRequestsEventListener);
			}

			FirebaseCountBasicServiceRequestsEventListener = null;

			FirebaseBasicServiceRequestsQuery = null;

			this.BasicServiceRequestMonitorDialog?.Dismiss();
			this.BasicServiceRequestMonitorDialog = null;

			this.BasicServiceRequestsItemsRecycler?.SetLayoutManager(null);
			this.BasicServiceRequestsItemsRecycler?.SetAdapter(null);

			this.SimpleAudioPlayer?.Dispose();
			this.SimpleAudioPlayer = null;

		}

		protected override void OnSaveInstanceState(Bundle outState)
		{
			SaveCurrentMode();
			base.OnSaveInstanceState(outState);
		}

		private void SaveCurrentMode()
		{
			var existingExtras = this.Intent.Extras ?? new Bundle();
			existingExtras.PutString(nameof(ServiceName), this.ServiceName);
			this.Intent.PutExtras(existingExtras);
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

		public void HandleDetailsClick()
		{
			this.IsInDetailsMode = !this.IsInDetailsMode;

			DisposeSubscriptions();

			Init();

			this.DetailsFab.BackgroundTintList = this.IsInDetailsMode ?
				new Android.Content.Res.ColorStateList(UIHelper.GetStates(), new int[] { Android.Graphics.Color.DarkGreen, Android.Graphics.Color.DarkGreen, Android.Graphics.Color.DarkGreen, Android.Graphics.Color.DarkGreen }) :
				new Android.Content.Res.ColorStateList(UIHelper.GetStates(), new int[] { UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor() });
		}

		public void HandleCountMealRequests(List<BasicServiceRequest> models)
		{
			int modelsCount = default(int);

			if (this.IsInDetailsMode)
			{
				modelsCount = models.Count;
			}
			else
			{
				//TODO:Verify this!
				modelsCount = models.Count(model => model.Status == Enums.BasicServiceRequestsStatus.Received);
			}

			if (modelsCount == 0)
			{
				//Hide the loader				
				this.BasicServiceRequestsProgress.Visibility = ViewStates.Gone;

				//Show no items msg
				this.NoItemsTextView.Visibility = ViewStates.Visible;
			}
			else
			{
				//Hide the loader
				this.BasicServiceRequestsProgress.Visibility = ViewStates.Gone;

				//Hide no items msg
				this.NoItemsTextView.Visibility = ViewStates.Gone;
			}
		}

		public void HandleBasicServiceRequestAdded(BasicServiceRequest addedItem)
		{
			if (this.BasicServiceRequestsItemsRecycler.GetAdapter() is BasicServiceRequestsMonitorItemsAdapter basicServiceRequestsMonitorAdapter)
			{
				if (this.IsInDetailsMode)
				{
					basicServiceRequestsMonitorAdapter.InsertModelItemOnTop(addedItem);

					basicServiceRequestsMonitorAdapter.NotifyItemInserted(0);

					this.BasicServiceRequestsItemsRecycler.SmoothScrollToPosition(0);
				}
				else
				{
					if (addedItem.Status == Enums.BasicServiceRequestsStatus.Received)
					{
						basicServiceRequestsMonitorAdapter.InsertModelItemOnTop(addedItem);

						basicServiceRequestsMonitorAdapter.NotifyItemInserted(0);

						this.BasicServiceRequestsItemsRecycler.SmoothScrollToPosition(0);

						if(addedItem.RequestTime > MonitorLoadTime)
						{
							SimpleAudioPlayer?.Play();
						}
					}
				}

				//Update UI if no items!
				if (basicServiceRequestsMonitorAdapter.GetModel().Count > 0)
				{
					//Hide no items msg
					this.NoItemsTextView.Visibility = ViewStates.Gone;
				}
			}
		}

		public void HandleBasicServiceRequestChanged(BasicServiceRequest updatedItem)
		{
			if (this.BasicServiceRequestsItemsRecycler.GetAdapter() is BasicServiceRequestsMonitorItemsAdapter basicServiceRequestsMonitorAdapter)
			{
				var oldItem = basicServiceRequestsMonitorAdapter?.GetModel().FirstOrDefault(m => m.Key == updatedItem.Key);

				if (this.IsInDetailsMode)
				{
					var oldItemIndex = basicServiceRequestsMonitorAdapter.GetModel().IndexOf(oldItem);
					if (oldItemIndex != -1)
					{
						basicServiceRequestsMonitorAdapter.NotifyItemChanged((int)oldItemIndex);
					}
				}
				else
				{
					if (oldItem != null && oldItem.Status != updatedItem.Status)
					{
						var oldItemIndex = basicServiceRequestsMonitorAdapter.GetModel().IndexOf(oldItem);
						if (oldItemIndex != -1)
						{
							if (updatedItem.Status == Enums.BasicServiceRequestsStatus.Accepted || 
							    updatedItem.Status == Enums.BasicServiceRequestsStatus.Declined ||
							    updatedItem.Status == Enums.BasicServiceRequestsStatus.UserCanceled)
							{
								basicServiceRequestsMonitorAdapter.RemoveModelItem(oldItemIndex);
								basicServiceRequestsMonitorAdapter.NotifyItemRemoved(oldItemIndex);
							}
						}
					}
				}

				//Update UI if no items!
				if (basicServiceRequestsMonitorAdapter.GetModel().Count == 0)
				{
					//Show no items msg
					this.NoItemsTextView.Visibility = ViewStates.Visible;
				}
			}
		}

		public void HandleBasicServiceRequestRemoved(string removedItemKey)
		{
			if (this.BasicServiceRequestsItemsRecycler.GetAdapter() is BasicServiceRequestsMonitorItemsAdapter basicServiceRequestsMonitorAdapter)
			{
				var oldItem = basicServiceRequestsMonitorAdapter.GetModel().FirstOrDefault(m => m.Key == removedItemKey);

				if (oldItem != null)
				{
					var oldItemIndex = basicServiceRequestsMonitorAdapter.GetModel().IndexOf(oldItem);
					basicServiceRequestsMonitorAdapter.RemoveModelItem(oldItemIndex);
					basicServiceRequestsMonitorAdapter.NotifyItemRemoved(oldItemIndex);
				}
				//Update UI if no items!
				if (basicServiceRequestsMonitorAdapter.GetModel().Count == 0)
				{
					//Show no items msg
					this.NoItemsTextView.Visibility = ViewStates.Visible;
				}
			}
		}

		public void HandleButtonAClick(string keyItemClicked, Enums.BasicServiceRequestsStatus currentStatus)
		{
			if (currentStatus == Enums.BasicServiceRequestsStatus.Received)
			{
				//Decline clicked
				var updateStatusTask = new UpdateBasicServiceRequestStatusTask(this, this.ServiceName, keyItemClicked, Enums.BasicServiceRequestsStatus.Declined);
				updateStatusTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
			}
		}

		public void HandleButtonBClick(string key, Enums.BasicServiceRequestsStatus currentStatus)
		{
			Enums.BasicServiceRequestsStatus? newStatus = null;
			if (currentStatus == Enums.BasicServiceRequestsStatus.Received)
			{
				//Accept Clicked
				newStatus = Enums.BasicServiceRequestsStatus.Accepted;
			}

			if (newStatus != null)
			{
				var updateStatusTask = new UpdateBasicServiceRequestStatusTask(this,this.ServiceName, key, (Enums.BasicServiceRequestsStatus)newStatus);
				updateStatusTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
			}
			else
			{
				var adapter = this.BasicServiceRequestsItemsRecycler.GetAdapter() as BasicServiceRequestsMonitorItemsAdapter;
				if (adapter == null)
					return;

				var basicServiceRequestModelItem = adapter.GetModel().FirstOrDefault(m => m.Key == key);
				if (basicServiceRequestModelItem != null)
				{
					var itemIndex = adapter.GetModel().IndexOf(basicServiceRequestModelItem);

					if (itemIndex == -1)
						return;

					if (this.BasicServiceRequestsItemsRecycler.FindViewHolderForAdapterPosition(itemIndex) is
						BasicServiceRequestsMonitorItemViewHolder holder)
					{
						holder.ProgressBarForButtonA.Visibility = ViewStates.Gone;
						holder.ProgressBarForButtonB.Visibility = ViewStates.Gone;
					}
				}
			}
		}

		public void HandleButtonClickResponse(string key, bool failed)
		{
			var adapter = this.BasicServiceRequestsItemsRecycler.GetAdapter() as BasicServiceRequestsMonitorItemsAdapter;
			
			if (adapter == null)
				return;
			
			if (failed)
			{
				var basicServiceRequestModelItem = adapter.GetModel().FirstOrDefault(m => m.Key == key);
				if (basicServiceRequestModelItem != null)
				{
					var itemIndex = adapter.GetModel().IndexOf(basicServiceRequestModelItem);
					if (this.BasicServiceRequestsItemsRecycler.FindViewHolderForAdapterPosition(itemIndex) is BasicServiceRequestsMonitorItemViewHolder holder)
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
				var basicServiceRequestModelItem = adapter.GetModel().FirstOrDefault(m => m.Key == key);
				if (basicServiceRequestModelItem != null)
				{
					var itemIndex = adapter.GetModel().IndexOf(basicServiceRequestModelItem);

					if (itemIndex == -1)
						return;

					if (this.BasicServiceRequestsItemsRecycler.FindViewHolderForAdapterPosition(itemIndex) is
						BasicServiceRequestsMonitorItemViewHolder holder)
					{
						holder.ProgressBarForButtonA.Visibility = ViewStates.Gone;
						holder.ProgressBarForButtonB.Visibility = ViewStates.Gone;
					}
				}
			}
		}

		public void HandleButtonViewClick(string keyItemClicked)
		{
			var basicServiceRequestsMonitorAdapter = this.BasicServiceRequestsItemsRecycler.GetAdapter() as BasicServiceRequestsMonitorItemsAdapter;
			var modelItem = basicServiceRequestsMonitorAdapter?.GetModel()?.FirstOrDefault(m => m.Key == keyItemClicked);
			if (modelItem != null)
			{
				this.BasicServiceRequestMonitorDialog?.Dismiss();
				this.BasicServiceRequestMonitorDialog = new BasicServiceDialogFragment(modelItem);
				this.BasicServiceRequestMonitorDialog.Show(this.SupportFragmentManager, "basic_service_dialog");
			}
		}

		private class FirebaseBasicServiceRequestChildEventListener : Java.Lang.Object, IChildEventListener
		{
			private WeakReference<BasicServiceRequestMonitorActivity> weekBasicServiceRequestMonitorActivity;
			

			public FirebaseBasicServiceRequestChildEventListener(BasicServiceRequestMonitorActivity activity)
			{
				this.weekBasicServiceRequestMonitorActivity = new WeakReference<BasicServiceRequestMonitorActivity>(activity);
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnChildAdded(DataSnapshot snapshot, string previousChildName)
			{
				this.weekBasicServiceRequestMonitorActivity.TryGetTarget(out var basicServiceRequestMonitorActivity);
				if (basicServiceRequestMonitorActivity != null && snapshot?.Value != null)
				{
					var requestTime = long.Parse(snapshot.Child("RequestTime").Value.ToString());
					var status = int.Parse(snapshot.Child("Status").Value.ToString()).ToString();
					var id = snapshot.Child("Id").Value.ToString();
					var installationId = snapshot.Child("InstallationId").Value.ToString();
					var actionData = snapshot.Child("ActionData").Value.ToString();
					var userIdentifier = snapshot.Child("UserIdentifier").Value.ToString();
					var reservationCode = snapshot.Child("ReservationCode").Value.ToString();
					
					var basicServiceRequest = BasicServiceRequest.Factory.FromFirebaseObject(status, snapshot.Key);

					basicServiceRequest.Key = snapshot.Key;
					basicServiceRequest.Id = id;
					basicServiceRequest.InstallationId = installationId;
					basicServiceRequest.RequestTime = requestTime;
					basicServiceRequest.ReservationCode = reservationCode;
					basicServiceRequest.ActionData = actionData;
					basicServiceRequest.UserIdentifier = userIdentifier;

					basicServiceRequestMonitorActivity.HandleBasicServiceRequestAdded(basicServiceRequest);
				}
			}

			public void OnChildChanged(DataSnapshot snapshot, string previousChildName)
			{
				this.weekBasicServiceRequestMonitorActivity.TryGetTarget(out var basicServiceRequestMonitorActivity);
				if (basicServiceRequestMonitorActivity != null && snapshot?.Value != null)
				{
					var requestTime = long.Parse(snapshot.Child("RequestTime").Value.ToString());
					var status = int.Parse(snapshot.Child("Status").Value.ToString()).ToString();
					var id = snapshot.Child("Id").Value.ToString();
					var installationId = snapshot.Child("InstallationId").Value.ToString();
					var actionData = snapshot.Child("ActionData").Value.ToString();
					var userIdentifier = snapshot.Child("UserIdentifier").Value.ToString();
					var reservationCode = snapshot.Child("ReservationCode").Value.ToString();
					
					var basicServiceRequest = BasicServiceRequest.Factory.FromFirebaseObject(status, snapshot.Key);
					
					basicServiceRequest.Key = snapshot.Key;
					basicServiceRequest.Id = id;
					basicServiceRequest.InstallationId = installationId;
					basicServiceRequest.RequestTime = requestTime;
					basicServiceRequest.ReservationCode = reservationCode;
					basicServiceRequest.ActionData = actionData;
					basicServiceRequest.UserIdentifier = userIdentifier;


					basicServiceRequestMonitorActivity.HandleBasicServiceRequestChanged(basicServiceRequest);
				}
			}

			public void OnChildMoved(DataSnapshot snapshot, string previousChildName)
			{

			}

			public void OnChildRemoved(DataSnapshot snapshot)
			{
				this.weekBasicServiceRequestMonitorActivity.TryGetTarget(out var basicServiceRequestMonitorActivity);
				if (basicServiceRequestMonitorActivity != null && snapshot?.Value != null)
				{
					var key = snapshot.Key;
					basicServiceRequestMonitorActivity.HandleBasicServiceRequestRemoved(key);
				}
			}
		}

		private class FirebaseBasicServiceRequestCountEventListener : Java.Lang.Object, IValueEventListener
		{
			private WeakReference<BasicServiceRequestMonitorActivity> weakBasicServiceRequestMonitorActivity;

			public FirebaseBasicServiceRequestCountEventListener(BasicServiceRequestMonitorActivity activity)
			{
				this.weakBasicServiceRequestMonitorActivity = new WeakReference<BasicServiceRequestMonitorActivity>(activity);
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnDataChange(DataSnapshot snapshot)
			{
				this.weakBasicServiceRequestMonitorActivity.TryGetTarget(out var activity);
				if (activity != null)
				{
					var basicRequestModels = new List<BasicServiceRequest>();					
					if (snapshot?.Value != null)
					{
						foreach (DataSnapshot childSnapshot in snapshot.Children.ToEnumerable())
						{
							var status = childSnapshot.Child("Status").Value.ToString();
							var model = BasicServiceRequest.Factory.FromFirebaseObject(status, childSnapshot.Key);
							basicRequestModels.Add(model);
						}
					}
					activity.HandleCountMealRequests(basicRequestModels);
				}
			}
		}

		private class DetailsFabClickListener : Java.Lang.Object, View.IOnClickListener
		{
			private WeakReference<BasicServiceRequestMonitorActivity> weakActivity;

			public DetailsFabClickListener(BasicServiceRequestMonitorActivity activity)
			{
				this.weakActivity = new WeakReference<BasicServiceRequestMonitorActivity>(activity);
			}

			public void OnClick(View v)
			{
				this.weakActivity.TryGetTarget(out BasicServiceRequestMonitorActivity activity);
				activity?.HandleDetailsClick();
			}
		}

		private class UpdateBasicServiceRequestStatusTask : AsyncTask
		{
			private WeakReference<BasicServiceRequestMonitorActivity> weakBasicServiceRequestMonitorActivity;
			private Enums.BasicServiceRequestsStatus newStatus;
			private string updateItemkey;
			private string resultResponse;
			private string serviceName;

			public UpdateBasicServiceRequestStatusTask(BasicServiceRequestMonitorActivity activity, string service, string key, Enums.BasicServiceRequestsStatus status)
			{
				this.weakBasicServiceRequestMonitorActivity = new WeakReference<BasicServiceRequestMonitorActivity>(activity);
				this.serviceName = service;
				this.newStatus = status;
				this.updateItemkey = key;
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				var httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

				Func<Task> addTokensToHeader = async () =>
				{
					var serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
					httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

					var firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();
					httpClient.DefaultRequestHeaders.Add("FirebaseUserToken", firebaseUserToken);
				};

				addTokensToHeader().Wait();

				var installationId = HotelApplication.Instance.InstallationId;

				Task<HttpResponseMessage> updateStatusTask = httpClient.GetAsync($"https://www.IlianthosHouses.com/UpdateStatus/BasicService/{this.serviceName}Requests/{this.updateItemkey}/{(int)this.newStatus}/{installationId}");

				Func<Task> updateStatus = async () =>
				{
					var response = await updateStatusTask;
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
				this.weakBasicServiceRequestMonitorActivity.TryGetTarget(out var activity);
				activity?.HandleButtonClickResponse(this.updateItemkey, string.IsNullOrEmpty(this.resultResponse));
			}
		}
	}

	public class BasicServiceRequestMonitorItemClickListener
	{
		private WeakReference<RecyclerView> weakBasicServiceRequestsMonitorRecycler;
		private WeakReference<BasicServiceRequestMonitorActivity> weakActivity;

		public BasicServiceRequestMonitorItemClickListener(RecyclerView recycler, BasicServiceRequestMonitorActivity activity)
		{
			this.weakBasicServiceRequestsMonitorRecycler = new WeakReference<RecyclerView>(recycler);
			this.weakActivity = new WeakReference<BasicServiceRequestMonitorActivity>(activity);
		}

		public void OnClick(View senderView, View itemView)
		{
			this.weakBasicServiceRequestsMonitorRecycler.TryGetTarget(out var recycler);
			this.weakActivity.TryGetTarget(out BasicServiceRequestMonitorActivity activity);

			if (recycler != null && activity!= null)
			{
				var itemPosition = recycler.GetChildAdapterPosition(itemView);
				var adapter = recycler.GetAdapter() as BasicServiceRequestsMonitorItemsAdapter;
				var holder = recycler.FindViewHolderForAdapterPosition(itemPosition) as BasicServiceRequestsMonitorItemViewHolder;

				if (adapter != null && holder != null)
				{
					var mealRequestModelItem = adapter.GetModel().ElementAt(itemPosition);

					//View Image Clicked
					if (senderView.Id == Resource.Id.basic_service_request_monitor_item_image)
					{
						activity.HandleButtonViewClick(mealRequestModelItem.Key);
					}
					//Button A Clicked
					else if (senderView.Id == Resource.Id.basic_service_request_monitor_item_button_A)
					{
						holder.ButtonA.Enabled = false;
						holder.ButtonB.Enabled = false;
						holder.ErrorImage.Visibility = ViewStates.Gone;
						holder.ProgressBarForButtonA.Visibility = ViewStates.Visible;
						activity.HandleButtonAClick(mealRequestModelItem.Key, mealRequestModelItem.Status);
					}
					//Button B Clicked
					else if (senderView.Id == Resource.Id.basic_service_request_monitor_item_button_B)
					{
						holder.ButtonA.Enabled = false;
						holder.ButtonB.Enabled = false;
						holder.ErrorImage.Visibility = ViewStates.Gone;
						holder.ProgressBarForButtonB.Visibility = ViewStates.Visible;
						activity.HandleButtonBClick(mealRequestModelItem.Key, mealRequestModelItem.Status);
					}
				}
			}
		}
	}
}
