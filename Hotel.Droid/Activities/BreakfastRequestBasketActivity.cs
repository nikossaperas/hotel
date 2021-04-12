using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Google.Android.Material.Snackbar;
using Hotel.Droid.Helpers;
using Hotel.Droid.Interfaces;
using Hotel.Droid.Services;
using System;
using System.Linq;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using Framework.Common;
using Java.Util.Concurrent.Atomic;
using Hotel.Droid.Adapters;
using Xamarin.Essentials;
using Firebase.Database;
using System.Threading.Tasks;
using Microsoft.AppCenter.Crashes;
using Framework.Helpers;
using Android.App;
using Android.Content.PM;
using Google.Android.Material.TextField;
using Hotel.Droid.Factories;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using System.Reactive.Subjects;

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class BreakfastRequestBasketActivity : AbstractActivity, IBreakfastActivity
	{
		private IDisposable ClickObservable { get; set; }
		private RecyclerView BreakfastItemsRecycler { get; set; }
		private ProgressBar BreakfastSubmitProgressBar { get; set; }
		private TextInputEditText NotesEditText { get; set; }
		private BreakfastRequest BreakfastRequest { get; set; }
		private Button BreakfastSubmitButton { get; set; }
		private GetBreakfastMenuTask GetMenuTask { get; set; }
		private AtomicBoolean SubmitBreakfastInProgress { get; set; }
		private ProgressBar BreakfastMenuProgressBar { get; set; }
		private IDisposable BasketSubscription { get; set; }
		private DatabaseReference FirebaseStatusDatabaseReference { get; set; }
		private IValueEventListener FirebaseStatusChangeEventListener { get; set; }
		private Subject<BreakfastRequest> BreakfastRequestSubject { get; set; }
		private IObservable<BasicServiceRequest> ServiceRequestObservable {get;set; }
		private IDisposable ServiceRequestSubscription{get;set; }

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);

			SetContentView(Resource.Layout.activity_breakfast_request_basket);

			if (this.SupportActionBar == null)
				return;

			this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
			this.SupportActionBar.SetDisplayShowHomeEnabled(true);

			this.SupportActionBar.SetDisplayShowCustomEnabled(true);
			this.SupportActionBar.SetDisplayShowTitleEnabled(false);

			View titleBarView = LayoutInflater.From(this)?.Inflate(Resource.Layout.activity_title_bar, null);
			if (titleBarView != null)
				this.SupportActionBar.CustomView = titleBarView;
		}

		public void Init()
		{
			if (ServicesProvider.BreakfastRequestBasket.GetBasketItems().Count == 0)
			{
				Finish();
			}

			TextView titleBarTextView = this.SupportActionBar?.CustomView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);
			if (titleBarTextView != null)
				titleBarTextView.Text = GetString(Resource.String.BreakfastRequest);

			this.SubmitBreakfastInProgress = new AtomicBoolean(false);

			this.ParentView = this.FindViewById<RelativeLayout>(Resource.Id.breakfast_request_basket_relative_layout);

			this.BreakfastItemsRecycler = this.FindViewById<RecyclerView>(Resource.Id.breakfast_request_basket_recyclerView);
			this.BreakfastSubmitButton = this.FindViewById<Button>(Resource.Id.breakfast_request_basket_submit_breakfast_request_button);
			this.BreakfastSubmitProgressBar = this.FindViewById<ProgressBar>(Resource.Id.breakfast_request_basket_submit_request_progress);
			this.BreakfastMenuProgressBar = this.FindViewById<ProgressBar>(Resource.Id.breakfast_request_basket_menu_progress);
			this.NotesEditText = this.FindViewById<TextInputEditText>(Resource.Id.breakfast_request_basket_notes_edit_text);

			if (this.BreakfastItemsRecycler == null || this.BreakfastSubmitButton == null || this.BreakfastSubmitProgressBar == null)
			{
				return;
			}

			if (this.BreakfastItemsRecycler.GetLayoutManager() == null)
				this.BreakfastItemsRecycler.SetLayoutManager(new LinearLayoutManager(this, LinearLayoutManager.Vertical, false));

			this.BreakfastItemsRecycler.SaveEnabled = true;
			this.BreakfastItemsRecycler.NestedScrollingEnabled = false;

			BindSubscriptions();
			InitFlow();
		}

		private void InitFlow()
		{
			this.BreakfastMenuProgressBar.Visibility = ViewStates.Visible;

			//Make an Async call to get the model from the server
			this.GetMenuTask = new GetBreakfastMenuTask(this);
			this.GetMenuTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		private void BindSubscriptions()
		{
			this.BasketSubscription?.Dispose();
			this.BasketSubscription = ServicesProvider.BreakfastRequestBasket.GetObservable().
			 SubscribeOn(TaskPoolScheduler.Default)
			.ObserveOn(SynchronizationContext.Current)
			.Subscribe(onNext:
				 (obj) =>
				 {
					 MainThread.BeginInvokeOnMainThread(() =>
					 {
						 UpdateBasketView();
					 });
				 });

			this.ClickObservable?.Dispose();
			this.ClickObservable = Observable.FromEventPattern(
					handler => this.BreakfastSubmitButton.Click += handler,
					handler => this.BreakfastSubmitButton.Click -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) =>
				{
					SubmitMealRequest();
				});
		}

		private void UpdateBasketView()
		{
			if (ServicesProvider.BreakfastRequestBasket.GetBasketCount() == 0)
			{
				this.Finish();
				return;
			}

			(this.BreakfastItemsRecycler.GetAdapter() as BreakfastRequestBasketAdapter)?.SetModel(ServicesProvider.BreakfastRequestBasket.GetBasketItems().Select(i => i.GetCopy()).ToList());
			this.BreakfastItemsRecycler?.GetAdapter()?.NotifyDataSetChanged();
		}

		protected override void OnStop()
		{
			CancelCurrentBreakfastRequest();
			DisposeSubscriptions();
			base.OnStop();
		}

		protected override void OnResume()
		{
			Init();
			base.OnResume();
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

		public void HandleBreakfastMenuVersion(string version)
		{

		}

		public void HandleBreakfstMenuModel(BreakfastMenu menu, string message)
		{
			if (!UIHelper.IsActivityVisible(this))
				return;

			this.BreakfastMenuProgressBar.Visibility = ViewStates.Gone;

			if (menu != null && string.IsNullOrEmpty(message))
			{
				ServicesProvider.BreakfastRequestBasket.SetMenuModel(menu.ToBreakfastMenuItemFlatModels(), menu.Version);

				ServicesProvider.BreakfastRequestBasket.UpdateBasketItemsFromLatestMenu();

				this.BreakfastItemsRecycler.SetAdapter(new BreakfastRequestBasketAdapter(ServicesProvider.BreakfastRequestBasket.GetBasketItems()));
				this.BreakfastItemsRecycler?.GetAdapter()?.NotifyDataSetChanged();
			}
			else
			{
				UIHelper.ShowSnackBar(this, message, Snackbar.LengthIndefinite);
			}
		}

		private void SubmitMealRequest()
		{
			if (this.SubmitBreakfastInProgress.GetAndSet(true))
			{
				return;
			}

			MainThread.BeginInvokeOnMainThread(() =>
			{
				this.BreakfastSubmitProgressBar.Visibility = ViewStates.Visible;
			});

			string notes = this.NotesEditText.Text;

			Task.Run(async () =>
			{
				string appCenterInstallId = HotelApplication.Instance.InstallationId;
				string reservationCode = (await SecureStorage.GetAsync("ReservationCode")).ToString();
				string roomNumber = (await SecureStorage.GetAsync("RoomNumber")).ToString();
				string email = (await SecureStorage.GetAsync("Email")).ToString();
				string userIdentifier = Utils.GetUserIdentifier(roomNumber, email);

				this.BreakfastRequest = BreakfastRequestModelFactory.NewBreakfastRequest(appCenterInstallId, reservationCode, roomNumber, userIdentifier, notes, ServicesProvider.BreakfastRequestBasket.GetBasketItems());

				string BreakfastRequestKey = null;
				bool isRealTime = false;

				try
				{
					using (HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler()))
					{
						string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
						httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

						string jsonContent = JsonConvert.SerializeObject(this.BreakfastRequest);
						StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

						HttpResponseMessage breakfastRequestResultsResponse = await httpClient.PostAsync(Urls.GetPostBreakfastRequestUrl(), content);
						BreakfastRequestKey = breakfastRequestResultsResponse.Content.ReadAsStringAsync().Result;

						HttpResponseMessage resultsResponse = await httpClient.GetAsync(Urls.GetIsRealTimeServiceUrl(Enums.RoomServices.Breakfast.ToString()));
						isRealTime = bool.Parse(await resultsResponse.Content.ReadAsStringAsync());
					}
				}
				catch (Exception ex)
				{
					Crashes.TrackError(ex);
				}

				HandleServiceRequestResponse(isRealTime, BreakfastRequestKey);
			});
		}

		private void HandleServiceRequestResponse(bool isRealTime, string breakfastRequestKey)
		{
			if (string.IsNullOrEmpty(breakfastRequestKey))
			{
				MainThread.BeginInvokeOnMainThread(() =>
				{
					this.BreakfastSubmitProgressBar.Visibility = ViewStates.Gone;
					UIHelper.ShowSnackBar(this, this.GetString(Resource.String.general_error_message), Snackbar.LengthShort);
				});

				return;
			}
			else
			{
				this.BreakfastRequest.Key = breakfastRequestKey;
				this.BreakfastRequest.Status = isRealTime ? Enums.BasicServiceRequestsStatus.Received : Enums.BasicServiceRequestsStatus.Keep;

				//Send Notification Partner
				var notificationTask = new PostBreakfastServiceRequestNotificationTask(nameof(BreakfastRequest), breakfastRequestKey);
				notificationTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);

				if (isRealTime)
				{
					CreateServiceRequestSubscription(breakfastRequestKey);

					//Subscribe to Firebase to listen for updates on the Service Request
					//Any update comes push it to the local subject!
					if (this.FirebaseStatusChangeEventListener != null)
						this.FirebaseStatusDatabaseReference?.RemoveEventListener(this.FirebaseStatusChangeEventListener);

					this.FirebaseStatusDatabaseReference = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetCollectionName(Enums.RoomServices.Breakfast)).Child(breakfastRequestKey).Child("Status");

					this.FirebaseStatusChangeEventListener = new FirebaseBreakfastRequestStatusChangeListener(this, breakfastRequestKey);
					this.FirebaseStatusDatabaseReference.AddValueEventListener(this.FirebaseStatusChangeEventListener);
				}
				else
				{
					//TODO!!
				}
			}
		}

		private void CreateServiceRequestSubscription(string key)
		{
			DisposeServiceRequestSubscriptions();

			this.BreakfastRequestSubject = new Subject<BreakfastRequest>();

			//TODO:!!
		}

		public void HandleServiceRequestStatusChange(string status, string key)
		{
			BreakfastRequest serviceModel = BreakfastRequestModelFactory.FromStatusAndKey(status, key);

			this.BreakfastRequest.Status = serviceModel.Status;

			if (this.BreakfastRequest.Status == Enums.BasicServiceRequestsStatus.Received || this.BreakfastRequest.Status == Enums.BasicServiceRequestsStatus.SystemCanceled)
			{

			}
			else
			{
				this.BreakfastSubmitProgressBar.Visibility = ViewStates.Gone;
				this.BreakfastRequestSubject.OnNext(serviceModel);
			}
		}

		private void CancelCurrentBreakfastRequest()
		{
			if (this.BreakfastRequest?.Status != Enums.BasicServiceRequestsStatus.Received)
				return;

			//Update the status of the service request to canceled
			if (!string.IsNullOrEmpty(this.BreakfastRequest?.Key))
			{
				UpdateServiceStatus(this.BreakfastRequest.Key, Enums.BasicServiceRequestsStatus.UserCanceled);
			}
		}

		private void UpdateServiceStatus(string serviceKey, Enums.BasicServiceRequestsStatus newStatus)
		{
			try
			{
				Task.Run(async () =>
				{
					using (HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler()))
					{
						string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
						httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

						string firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();
						httpClient.DefaultRequestHeaders.Add("FirebaseUserToken", firebaseUserToken);

						string url = Urls.GetBreakfastRequestStatusUpdateUrl(serviceKey, ((int)newStatus).ToString());

						await httpClient.GetAsync(url);
					}
				});
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
		}

		private void DisposeServiceRequestSubscriptions()
		{
			this.BreakfastRequestSubject?.Dispose();
			this.BreakfastRequestSubject = null;

			this.ServiceRequestObservable = null;

			this.ServiceRequestSubscription?.Dispose();
			this.ServiceRequestSubscription = null;
		}

		public void DisposeFirebaseSubscriptions()
		{
			if (FirebaseStatusChangeEventListener != null)
				FirebaseStatusDatabaseReference?.RemoveEventListener(FirebaseStatusChangeEventListener);

			FirebaseStatusChangeEventListener = null;
		}

		public void DisposeSubscriptions()
		{
			this.GetMenuTask?.Cancel(true);
			this.GetMenuTask = null;
			this.ClickObservable?.Dispose();
			this.ClickObservable = null;

			(this.BreakfastItemsRecycler?.GetAdapter())?.Dispose();
			this.BreakfastItemsRecycler?.SetAdapter(null);

			this.BasketSubscription?.Dispose();
			this.BasketSubscription = null;

			DisposeFirebaseSubscriptions();
			DisposeServiceRequestSubscriptions();
		}

		private class PostBreakfastServiceRequestNotificationTask : AsyncTask
		{
			private string key;
			private string serviceType;

			public PostBreakfastServiceRequestNotificationTask(string serviceType, string key)
			{
				this.key = key;
				this.serviceType = serviceType;
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				HotelHttpClient httpClient = null;
				try
				{
					httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

					Func<Task> SendNotification = async () =>
					{
						string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
						httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

						await httpClient.GetAsync(Urls.GetSendBreakfastServiceRequestNotificationToPartnerUrl(this.serviceType, this.key));
					};

					SendNotification().Wait();
				}
				catch (Exception ex)
				{
					Crashes.TrackError(ex);
				}
				finally
				{
					httpClient?.Dispose();
				}
				return null;
			}
		}

		private class FirebaseBreakfastRequestStatusChangeListener : Java.Lang.Object, IValueEventListener
		{
			private WeakReference<BreakfastRequestBasketActivity> weakActivity;
			private string key;

			public FirebaseBreakfastRequestStatusChangeListener(BreakfastRequestBasketActivity activity, string key)
			{
				this.weakActivity = new WeakReference<BreakfastRequestBasketActivity>(activity);
				this.key = key;
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnDataChange(DataSnapshot snapshot)
			{
				this.weakActivity.TryGetTarget(out BreakfastRequestBasketActivity activity);
				activity?.HandleServiceRequestStatusChange(snapshot.Value.ToString(), this.key);
			}
		}
	}
}