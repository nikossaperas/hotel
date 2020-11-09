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
using Framework.Helpers;

namespace Hotel.Droid.Activities
{
	[Activity(Label = "Basic Service Requests Monitor", ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class BasicServiceRequestMonitorActivity : AbstractActivity
	{
		private string _serviceName;
		private Enums.RoomServices? _roomServices;
		private Enums.HotelServices? _hotelServices;
		private RecyclerView _basicServiceRequestsItemsRecycler;
		private Query _firebaseBasicServiceRequestsQuery;
		private IChildEventListener _firebaseBasicServiceRequestsChildEventListener;
		private IValueEventListener _firebaseCountBasicServiceRequestsEventListener;
		private Android.Support.V4.App.DialogFragment _basicServiceRequestMonitorDialog;
		private TextView _noItemsTextView;
		private ProgressBar _basicServiceRequestsProgress;
		private bool _isInDetailsMode;
		private MarginItemDecoration _itemDecoration;
		private FloatingActionButton DetailsFab { get; set; }
		private ISimpleAudioPlayer _simpleAudioPlayer;
		private long _monitorLoadTime;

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
				_monitorLoadTime = DroidUtils.GetCurrentUnixTimeInMilliseconds();

				if (_simpleAudioPlayer == null)
				{
					_simpleAudioPlayer = CrossSimpleAudioPlayer.CreateSimpleAudioPlayer();
					Stream beepStream = GetType().Assembly.GetManifestResourceStream("com.realtimemechanics.hotel.droid.Resources.beep.mp3");
					_simpleAudioPlayer.Load(beepStream);
				}
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}

			this._serviceName = this.Intent.GetStringExtra(nameof(_serviceName));

			if (string.IsNullOrEmpty(this._serviceName))
				Finish();

			if (Enum.TryParse(typeof(Enums.RoomServices), this._serviceName, out object roomServices))
				this._roomServices = (Enums.RoomServices)roomServices;

			if (Enum.TryParse(typeof(Enums.HotelServices), this._serviceName, out object hotelServices))
				this._hotelServices = (Enums.HotelServices)hotelServices;

			SetPageTitle();


			this._basicServiceRequestsItemsRecycler = this.FindViewById<RecyclerView>(Resource.Id.basic_service_requests_monitor_recyclerView);
			this._basicServiceRequestsItemsRecycler.SetLayoutManager(new LinearLayoutManager(this, LinearLayoutManager.Vertical, false));

			if (this._itemDecoration != null)
				this._basicServiceRequestsItemsRecycler.RemoveItemDecoration(this._itemDecoration);

			this._itemDecoration = new MarginItemDecoration((int)Resources.GetDimension(Resource.Dimension.recycler_items_space));
			this._basicServiceRequestsItemsRecycler.AddItemDecoration(_itemDecoration);

			this._basicServiceRequestsProgress = this.FindViewById<ProgressBar>(Resource.Id.basic_service_requests_monitor_progress);
			this._noItemsTextView = this.FindViewById<TextView>(Resource.Id.basic_service_requests_monitor_no_items_text);

			this.DetailsFab = this.FindViewById<FloatingActionButton>(Resource.Id.basic_service_requests_monitor_details_fab);
			this.DetailsFab.SetOnClickListener(new DetailsFabClickListener(this));
			this.DetailsFab.BackgroundTintList = new Android.Content.Res.ColorStateList(UIHelper.GetStates(), new int[] { UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor() });

			//Show loader
			this._basicServiceRequestsProgress.Visibility = ViewStates.Visible;

			this._basicServiceRequestsItemsRecycler.SetAdapter(new BasicServiceRequestsMonitorItemsAdapter(new List<BasicServiceRequest>(), new BasicServiceRequestMonitorItemClickListener(this._basicServiceRequestsItemsRecycler, this), this._isInDetailsMode, this._serviceName));

			//Connect to Firebase and get the models!
			if (_firebaseBasicServiceRequestsChildEventListener != null)
			{
				_firebaseBasicServiceRequestsQuery?.RemoveEventListener(_firebaseBasicServiceRequestsChildEventListener);
			}

			if (_firebaseCountBasicServiceRequestsEventListener != null)
			{
				_firebaseBasicServiceRequestsQuery?.RemoveEventListener(_firebaseCountBasicServiceRequestsEventListener);
			}

			if (_firebaseBasicServiceRequestsQuery == null)
			{
				_firebaseBasicServiceRequestsQuery = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetCollectionName(this._serviceName)).OrderByChild("RequestTime");
			}

			_firebaseBasicServiceRequestsChildEventListener = new FirebaseBasicServiceRequestChildEventListener(this);

			_firebaseBasicServiceRequestsQuery.AddChildEventListener(_firebaseBasicServiceRequestsChildEventListener);

			_firebaseCountBasicServiceRequestsEventListener = new FirebaseBasicServiceRequestCountEventListener(this);

			_firebaseBasicServiceRequestsQuery.AddListenerForSingleValueEvent(_firebaseCountBasicServiceRequestsEventListener);
		}

		private void SetPageTitle()
		{
			if (this.SupportActionBar == null)
				return;

			string pageTitle = string.Empty;
			if (this._roomServices != null)
			{
				pageTitle = DroidUtils.GetRoomServicePageTitle((Enums.RoomServices)this._roomServices);
			}
			else if (this._hotelServices != null)
			{
				pageTitle = DroidUtils.GetHotelServicePageTitle((Enums.HotelServices)this._hotelServices);
			}

			this.SupportActionBar.TitleFormatted = UIHelper.GetSpannableWithFontForString(this, pageTitle);
		}

		private void DisposeSubscriptions()
		{
			if (_firebaseBasicServiceRequestsChildEventListener != null)
			{
				_firebaseBasicServiceRequestsQuery?.RemoveEventListener(_firebaseBasicServiceRequestsChildEventListener);
			}

			_firebaseBasicServiceRequestsChildEventListener = null;

			if (_firebaseCountBasicServiceRequestsEventListener != null)
			{
				_firebaseBasicServiceRequestsQuery?.RemoveEventListener(_firebaseCountBasicServiceRequestsEventListener);
			}

			_firebaseCountBasicServiceRequestsEventListener = null;

			_firebaseBasicServiceRequestsQuery = null;

			this._basicServiceRequestMonitorDialog?.Dismiss();
			this._basicServiceRequestMonitorDialog = null;

			this._basicServiceRequestsItemsRecycler?.SetLayoutManager(null);
			this._basicServiceRequestsItemsRecycler?.SetAdapter(null);

			this._simpleAudioPlayer?.Dispose();
			this._simpleAudioPlayer = null;

		}

		protected override void OnSaveInstanceState(Bundle outState)
		{
			SaveCurrentMode();
			base.OnSaveInstanceState(outState);
		}

		private void SaveCurrentMode()
		{
			Bundle existingExtras = this.Intent.Extras ?? new Bundle();
			existingExtras.PutString(nameof(_serviceName), this._serviceName);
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
			this._isInDetailsMode = !this._isInDetailsMode;

			DisposeSubscriptions();

			Init();

			this.DetailsFab.BackgroundTintList = this._isInDetailsMode ?
				new Android.Content.Res.ColorStateList(UIHelper.GetStates(), new int[] { Android.Graphics.Color.DarkGreen, Android.Graphics.Color.DarkGreen, Android.Graphics.Color.DarkGreen, Android.Graphics.Color.DarkGreen }) :
				new Android.Content.Res.ColorStateList(UIHelper.GetStates(), new int[] { UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor() });
		}

		public void HandleCountMealRequests(List<BasicServiceRequest> models)
		{
			int modelsCount = this._isInDetailsMode ? models.Count : models.Count(model => model.Status == Enums.BasicServiceRequestsStatus.Received);

			if (modelsCount == 0)
			{
				//Hide the loader				
				this._basicServiceRequestsProgress.Visibility = ViewStates.Gone;

				//Show no items msg
				this._noItemsTextView.Visibility = ViewStates.Visible;
			}
			else
			{
				//Hide the loader
				this._basicServiceRequestsProgress.Visibility = ViewStates.Gone;

				//Hide no items msg
				this._noItemsTextView.Visibility = ViewStates.Gone;
			}
		}

		public void HandleBasicServiceRequestAdded(BasicServiceRequest addedItem)
		{
			if (this._basicServiceRequestsItemsRecycler.GetAdapter() is BasicServiceRequestsMonitorItemsAdapter basicServiceRequestsMonitorAdapter)
			{
				if (this._isInDetailsMode)
				{
					basicServiceRequestsMonitorAdapter.InsertModelItemOnTop(addedItem);

					basicServiceRequestsMonitorAdapter.NotifyItemInserted(0);

					this._basicServiceRequestsItemsRecycler.SmoothScrollToPosition(0);
				}
				else
				{
					if (addedItem.Status == Enums.BasicServiceRequestsStatus.Received)
					{
						basicServiceRequestsMonitorAdapter.InsertModelItemOnTop(addedItem);

						basicServiceRequestsMonitorAdapter.NotifyItemInserted(0);

						this._basicServiceRequestsItemsRecycler.SmoothScrollToPosition(0);

						if (addedItem.RequestTime > _monitorLoadTime)
						{
							_simpleAudioPlayer?.Play();
						}
					}
				}

				//Update UI if no items!
				if (basicServiceRequestsMonitorAdapter.GetModel().Count > 0)
				{
					//Hide no items msg
					this._noItemsTextView.Visibility = ViewStates.Gone;
				}
			}
		}

		public void HandleBasicServiceRequestChanged(BasicServiceRequest updatedItem)
		{
			if (this._basicServiceRequestsItemsRecycler.GetAdapter() is BasicServiceRequestsMonitorItemsAdapter basicServiceRequestsMonitorAdapter)
			{
				BasicServiceRequest oldItem = basicServiceRequestsMonitorAdapter.GetModel().FirstOrDefault(m => m.Key == updatedItem.Key);

				if (this._isInDetailsMode)
				{
					int oldItemIndex = basicServiceRequestsMonitorAdapter.GetModel().IndexOf(oldItem);
					if (oldItemIndex != -1)
					{
						basicServiceRequestsMonitorAdapter.NotifyItemChanged(oldItemIndex);
					}
				}
				else
				{
					if (oldItem != null && oldItem.Status != updatedItem.Status)
					{
						int oldItemIndex = basicServiceRequestsMonitorAdapter.GetModel().IndexOf(oldItem);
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
					this._noItemsTextView.Visibility = ViewStates.Visible;
				}
			}
		}

		public void HandleBasicServiceRequestRemoved(string removedItemKey)
		{
			if (this._basicServiceRequestsItemsRecycler.GetAdapter() is BasicServiceRequestsMonitorItemsAdapter basicServiceRequestsMonitorAdapter)
			{
				BasicServiceRequest oldItem = basicServiceRequestsMonitorAdapter.GetModel().FirstOrDefault(m => m.Key == removedItemKey);

				if (oldItem != null)
				{
					int oldItemIndex = basicServiceRequestsMonitorAdapter.GetModel().IndexOf(oldItem);
					basicServiceRequestsMonitorAdapter.RemoveModelItem(oldItemIndex);
					basicServiceRequestsMonitorAdapter.NotifyItemRemoved(oldItemIndex);
				}
				//Update UI if no items!
				if (basicServiceRequestsMonitorAdapter.GetModel().Count == 0)
				{
					//Show no items msg
					this._noItemsTextView.Visibility = ViewStates.Visible;
				}
			}
		}

		public void HandleButtonAClick(string keyItemClicked, Enums.BasicServiceRequestsStatus currentStatus)
		{
			if (currentStatus == Enums.BasicServiceRequestsStatus.Received)
			{
				//Decline clicked
				UpdateBasicServiceRequestStatusTask updateStatusTask = new UpdateBasicServiceRequestStatusTask(this, this._serviceName, keyItemClicked, Enums.BasicServiceRequestsStatus.Declined);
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
				UpdateBasicServiceRequestStatusTask updateStatusTask = new UpdateBasicServiceRequestStatusTask(this, this._serviceName, key, (Enums.BasicServiceRequestsStatus)newStatus);
				updateStatusTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
			}
			else
			{
				BasicServiceRequestsMonitorItemsAdapter adapter = this._basicServiceRequestsItemsRecycler.GetAdapter() as BasicServiceRequestsMonitorItemsAdapter;
				if (adapter == null)
					return;

				BasicServiceRequest basicServiceRequestModelItem = adapter.GetModel().FirstOrDefault(m => m.Key == key);
				if (basicServiceRequestModelItem != null)
				{
					int itemIndex = adapter.GetModel().IndexOf(basicServiceRequestModelItem);

					if (itemIndex == -1)
						return;

					if (this._basicServiceRequestsItemsRecycler.FindViewHolderForAdapterPosition(itemIndex) is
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
			BasicServiceRequestsMonitorItemsAdapter adapter = this._basicServiceRequestsItemsRecycler.GetAdapter() as BasicServiceRequestsMonitorItemsAdapter;

			if (adapter == null)
				return;

			if (failed)
			{
				BasicServiceRequest basicServiceRequestModelItem = adapter.GetModel().FirstOrDefault(m => m.Key == key);
				if (basicServiceRequestModelItem != null)
				{
					int itemIndex = adapter.GetModel().IndexOf(basicServiceRequestModelItem);
					if (this._basicServiceRequestsItemsRecycler.FindViewHolderForAdapterPosition(itemIndex) is BasicServiceRequestsMonitorItemViewHolder holder)
					{
						holder.ButtonA.Enabled = true;
						holder.ButtonB.Enabled = true;
						holder.ProgressBarForButtonA.Visibility = ViewStates.Gone;
						holder.ProgressBarForButtonB.Visibility = ViewStates.Gone;
						UIHelper.ShowSnackBar(this,this.GetString(Resource.String.general_error), Snackbar.LengthLong);
					}
				}
			}
			else
			{
				BasicServiceRequest basicServiceRequestModelItem = adapter.GetModel().FirstOrDefault(m => m.Key == key);
				if (basicServiceRequestModelItem != null)
				{
					int itemIndex = adapter.GetModel().IndexOf(basicServiceRequestModelItem);

					if (itemIndex == -1)
						return;

					if (this._basicServiceRequestsItemsRecycler.FindViewHolderForAdapterPosition(itemIndex) is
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
			BasicServiceRequestsMonitorItemsAdapter basicServiceRequestsMonitorAdapter = this._basicServiceRequestsItemsRecycler.GetAdapter() as BasicServiceRequestsMonitorItemsAdapter;
			BasicServiceRequest modelItem = basicServiceRequestsMonitorAdapter?.GetModel()?.FirstOrDefault(m => m.Key == keyItemClicked);
			if (modelItem != null)
			{
				this._basicServiceRequestMonitorDialog?.Dismiss();
				this._basicServiceRequestMonitorDialog = new BasicServiceDialogFragment(modelItem);
				this._basicServiceRequestMonitorDialog.Show(this.SupportFragmentManager, "basic_service_dialog");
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
				this.weekBasicServiceRequestMonitorActivity.TryGetTarget(out BasicServiceRequestMonitorActivity basicServiceRequestMonitorActivity);
				if (basicServiceRequestMonitorActivity != null && snapshot?.Value != null)
				{
					long requestTime = long.Parse(snapshot.Child("RequestTime").Value.ToString());
					string status = int.Parse(snapshot.Child("Status").Value.ToString()).ToString();
					string id = snapshot.Child("Id").Value.ToString();
					string installationId = snapshot.Child("InstallationId").Value.ToString();
					string actionData = snapshot.Child("ActionData").Value.ToString();
					string userIdentifier = snapshot.Child("UserIdentifier").Value.ToString();
					string reservationCode = snapshot.Child("ReservationCode").Value.ToString();

					BasicServiceRequest basicServiceRequest = BasicServiceRequest.Factory.FromFirebaseObject(status, snapshot.Key);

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
				this.weekBasicServiceRequestMonitorActivity.TryGetTarget(out BasicServiceRequestMonitorActivity basicServiceRequestMonitorActivity);
				if (basicServiceRequestMonitorActivity != null && snapshot?.Value != null)
				{
					long requestTime = long.Parse(snapshot.Child("RequestTime").Value.ToString());
					string status = int.Parse(snapshot.Child("Status").Value.ToString()).ToString();
					string id = snapshot.Child("Id").Value.ToString();
					string installationId = snapshot.Child("InstallationId").Value.ToString();
					string actionData = snapshot.Child("ActionData").Value.ToString();
					string userIdentifier = snapshot.Child("UserIdentifier").Value.ToString();
					string reservationCode = snapshot.Child("ReservationCode").Value.ToString();

					BasicServiceRequest basicServiceRequest = BasicServiceRequest.Factory.FromFirebaseObject(status, snapshot.Key);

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
				this.weekBasicServiceRequestMonitorActivity.TryGetTarget(out BasicServiceRequestMonitorActivity basicServiceRequestMonitorActivity);
				if (basicServiceRequestMonitorActivity != null && snapshot?.Value != null)
				{
					string key = snapshot.Key;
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
				this.weakBasicServiceRequestMonitorActivity.TryGetTarget(out BasicServiceRequestMonitorActivity activity);
				if (activity != null)
				{
					List<BasicServiceRequest> basicRequestModels = new List<BasicServiceRequest>();
					if (snapshot?.Value != null)
					{
						foreach (DataSnapshot childSnapshot in snapshot.Children.ToEnumerable())
						{
							string status = childSnapshot.Child("Status").Value.ToString();
							BasicServiceRequest model = BasicServiceRequest.Factory.FromFirebaseObject(status, childSnapshot.Key);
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
			private Enums.BasicServiceRequestsStatus _newStatus;
			private string _updateItemkey;
			private string _resultResponse;
			private string _serviceName;

			public UpdateBasicServiceRequestStatusTask(BasicServiceRequestMonitorActivity activity, string service, string key, Enums.BasicServiceRequestsStatus status)
			{
				this.weakBasicServiceRequestMonitorActivity = new WeakReference<BasicServiceRequestMonitorActivity>(activity);
				this._serviceName = service;
				this._newStatus = status;
				this._updateItemkey = key;
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

				Func<Task> addTokensToHeader = async () =>
				{
					string serverApiToken = await SecureStorage.GetAsync("ServerAPIToken");
					httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverApiToken);

					string firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();
					httpClient.DefaultRequestHeaders.Add("FirebaseUserToken", firebaseUserToken);
				};

				addTokensToHeader().Wait();

				string installationId = HotelApplication.Instance.InstallationId;

				Task<HttpResponseMessage> updateStatusTask = httpClient.GetAsync(Urls.GetBasicServiceStatusUpdateUrl(Utils.GetCollectionName(this._serviceName), this._updateItemkey,((int)this._newStatus).ToString(),installationId));

				Func<Task> updateStatus = async () =>
				{
					HttpResponseMessage response = await updateStatusTask;
					this._resultResponse = await response.Content.ReadAsStringAsync();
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
				this.weakBasicServiceRequestMonitorActivity.TryGetTarget(out BasicServiceRequestMonitorActivity activity);
				activity?.HandleButtonClickResponse(this._updateItemkey, string.IsNullOrEmpty(this._resultResponse));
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
			this.weakBasicServiceRequestsMonitorRecycler.TryGetTarget(out RecyclerView recycler);
			this.weakActivity.TryGetTarget(out BasicServiceRequestMonitorActivity activity);

			if (recycler != null && activity != null)
			{
				int itemPosition = recycler.GetChildAdapterPosition(itemView);
				BasicServiceRequestsMonitorItemsAdapter adapter = recycler.GetAdapter() as BasicServiceRequestsMonitorItemsAdapter;
				BasicServiceRequestsMonitorItemViewHolder holder = recycler.FindViewHolderForAdapterPosition(itemPosition) as BasicServiceRequestsMonitorItemViewHolder;

				if (adapter != null && holder != null)
				{
					BasicServiceRequest mealRequestModelItem = adapter.GetModel().ElementAt(itemPosition);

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
