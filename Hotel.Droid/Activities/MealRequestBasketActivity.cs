using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Threading;
using System.Threading.Tasks;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.RecyclerView.Widget;
using FFImageLoading.Helpers;
using Firebase.Database;
using Framework.Common;
using Framework.Models;
using Google.Android.Material.Snackbar;
using Hotel.Droid.Adapters;
using Hotel.Droid.CustomViews;
using Hotel.Droid.Factories;
using Hotel.Droid.Helpers;
using Java.Util;
using Microsoft.AppCenter.Crashes;
using Newtonsoft.Json;
using Observable = System.Reactive.Linq.Observable;
using Framework.Helpers;
using Hotel.Droid.Services;
using Xamarin.Essentials;
using Object = Java.Lang.Object;

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class MealRequestBasketActivity : AbstractActivity
	{
		private IDisposable clickObservable;
		private IDisposable basketSubscription;
		private RecyclerView orderItemsRecycler;
		private TextView orderTotalTextView;
		private ProgressBar orderSubmitProgressBar;
		private MealRequest MealRequest;
		private RadioButton HaveOnRoomRadioButton;
		private Button orderSubmitButton;

		private FirebaseMealRequestsPostTask firebaseMealRequestTask;

		private DatabaseReference FirebaseStatusDatabaseReference;
		private IValueEventListener FirebaseStatusChangeEventListener;

		private Subject<MealRequest> MealRequestSubject;
		private IObservable<MealRequest> MealRequestObservable;
		private IDisposable MealRequestSubscription;
		private TextView MealRequestNotes;

		private int MealRequestNoPartnerResponseElapsedTime = default(int);
		private CustomAlertDialog MealRequestDialog;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);

			SetContentView(Resource.Layout.activity_meal_request_basket);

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

			titleBarTextView.Text = GetString(Resource.String.MealOrder);
			this.SupportActionBar.CustomView = titleBarView;
		}

		private void Init()
		{
			if (ServicesProvider.MealRequestBasket.GetBasketItems().Count == 0)
			{
				Finish();
			}

			this.orderItemsRecycler = FindViewById<RecyclerView>(Resource.Id.meal_request_basket_recyclerView);
			this.orderTotalTextView = FindViewById<TextView>(Resource.Id.meal_request_basket_total_textview);
			this.orderSubmitProgressBar = FindViewById<ProgressBar>(Resource.Id.meal_request_basket_submit_request_progress);
			this.HaveOnRoomRadioButton = FindViewById<RadioButton>(Resource.Id.meal_request_basket_room_checkbox);
			this.MealRequestNotes = FindViewById<TextView>(Resource.Id.meal_request_basket_notes_edit_text);
			this.ParentView = FindViewById<RelativeLayout>(Resource.Id.meal_request_basket_relative_content);
			this.orderTotalTextView = FindViewById<TextView>(Resource.Id.meal_request_basket_total_textview);
			this.orderSubmitButton = FindViewById<Button>(Resource.Id.meal_request_basket_submit_meal_request_button);

			if (this.orderItemsRecycler == null || this.orderTotalTextView == null ||
				this.orderSubmitProgressBar == null || this.HaveOnRoomRadioButton == null ||
				this.MealRequestNotes == null || this.ParentView == null ||
				this.orderTotalTextView == null || this.orderSubmitButton == null)
				return;

			if (this.orderItemsRecycler.GetLayoutManager() == null)
				this.orderItemsRecycler.SetLayoutManager(new LinearLayoutManager(this, LinearLayoutManager.Vertical, false));

			this.orderItemsRecycler.SaveEnabled = true;
			this.orderItemsRecycler.NestedScrollingEnabled = false;
			this.orderItemsRecycler.SetAdapter(new MealRequestBasketAdapter(ServicesProvider.MealRequestBasket.GetBasketItems()));
			this.orderItemsRecycler.GetAdapter().NotifyDataSetChanged();

			this.orderTotalTextView.Text = $"Total  {ServicesProvider.MealRequestBasket.GetBasketTotal()} €";

			this.orderSubmitProgressBar.Visibility = ViewStates.Gone;

			clickObservable?.Dispose();
			clickObservable = Observable.FromEventPattern(
					handler => this.orderSubmitButton.Click += handler,
					handler => this.orderSubmitButton.Click -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext:
					(obj) =>
					{
						SubmitMealOrder();
					});

			this.basketSubscription?.Dispose();
			this.basketSubscription = ServicesProvider.MealRequestBasket.GetObservable().
				 SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext:
					 (obj) =>
					 {
						 UpdateBasketView();
					 });

			this.MealRequest = null;
		}

		private void UpdateBasketView()
		{
			if (ServicesProvider.MealRequestBasket.GetBasketCount() == 0)
			{
				Finish();
			}
			else
			{
				this.orderItemsRecycler.SetAdapter(new MealRequestBasketAdapter(ServicesProvider.MealRequestBasket.GetBasketItems()));
				this.orderItemsRecycler.GetAdapter().NotifyDataSetChanged();

				this.orderTotalTextView.Text = $"Total  {ServicesProvider.MealRequestBasket.GetBasketTotal()} €";
			}
		}

		private void DisposeSubscriptions()
		{
			this.clickObservable?.Dispose();
			this.basketSubscription?.Dispose();
			this.orderItemsRecycler?.SetLayoutManager(null);
			this.orderItemsRecycler?.SetAdapter(null);

			this.firebaseMealRequestTask?.Cancel(true);
			this.firebaseMealRequestTask = null;

			MealRequestDialog?.Dismiss();
			MealRequestDialog = null;

			DisposeMealRequestSubscriptions();
			DisposeFirebaseSubscriptions();
		}

		public void DisposeMealRequestSubscriptions()
		{
			this.firebaseMealRequestTask?.Cancel(true);
			this.firebaseMealRequestTask = null;

			this.MealRequestSubject?.Dispose();
			this.MealRequestSubject = null;

			this.MealRequestObservable = null;

			this.MealRequestSubscription?.Dispose();
			this.MealRequestSubscription = null;
		}

		public void DisposeFirebaseSubscriptions()
		{
			if (FirebaseStatusChangeEventListener != null)
			{
				FirebaseStatusDatabaseReference?.RemoveEventListener(FirebaseStatusChangeEventListener);
			}
			FirebaseStatusChangeEventListener = null;
		}

		private void SubmitMealOrder()
		{
			this.orderSubmitProgressBar.Visibility = ViewStates.Visible;

			GetMealMenuTask getMealMenuTask = new GetMealMenuTask(this);
			getMealMenuTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		public void HandleMealMenuSubmitWithLatestMealMenuModel(MealMenu latestMenu, string message)
		{
			if (latestMenu != null && message == null)
			{
				ServicesProvider.MealRequestBasket.SetMenuModel(latestMenu.ToMealMenuItemFlatModels(), latestMenu.Version);
				ServicesProvider.MealRequestBasket.UpdateBasketItemsFromLatestMenu();
				if (ServicesProvider.MealRequestBasket.GetBasketItems().All(item => item.IsAvailable))
				{
					RequestMeal();
				}
				else
				{
					Init();
					UIHelper.ShowSnackBar(this, GetString(Resource.String.MealRequestItemsNotAvailable), Snackbar.LengthLong);
				}
			}
			else
			{
				this.orderSubmitProgressBar.Visibility = ViewStates.Gone;
				UIHelper.ShowSnackBar(this, GetString(Resource.String.general_error_message), Snackbar.LengthLong);
			}
		}

		private void RequestMeal()
		{
			string appCenterInstallId = HotelApplication.Instance.InstallationId;

			this.MealRequest = MealRequestModelsFactory.NewMealRequest(appCenterInstallId,
																	   this.MealRequestNotes.Text,
																	   this.HaveOnRoomRadioButton.Checked,
																	   ServicesProvider.MealRequestBasket.GetBasketItems(),
																	   ServicesProvider.MealRequestBasket.GetBasketTotal());

			this.firebaseMealRequestTask = new FirebaseMealRequestsPostTask(this, this.MealRequest);
			this.firebaseMealRequestTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		public void HandleFirebaseMealRequestResponse(string key)
		{
			if (this.MealRequest != null)
			{
				this.MealRequest.Key = key;
			}
			else
			{
				UIHelper.ShowSnackBar(this, GetString(Resource.String.general_error), Snackbar.LengthShort);
			}

			//Send Notification to Meal Request Partner
			PostMealRequestNotificationTask notificationTask = new PostMealRequestNotificationTask(key);
			notificationTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);

			CreateMealRequestSubscription(key);

			//Subscribe to Firebase to listen for updates on the Meal Request
			//Any update comes push it to the local subject!
			if (FirebaseStatusChangeEventListener != null)
				FirebaseStatusDatabaseReference?.RemoveEventListener(FirebaseStatusChangeEventListener);

			FirebaseStatusDatabaseReference = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetCollectionName(Enums.RoomServices.Meal)).Child(key).Child("Status");

			FirebaseStatusChangeEventListener = new FirebaseMealRequestStatusChangeListener(this, key);
			FirebaseStatusDatabaseReference.AddValueEventListener(FirebaseStatusChangeEventListener);
		}

		private void CreateMealRequestSubscription(string key)
		{
			DisposeMealRequestSubscriptions();

			this.MealRequestSubject = new Subject<MealRequest>();
			this.MealRequest.Key = key;

			Func<Exception, IObservable<MealRequest>> timeoutExceptionHandler = (ex) =>
			{
				if (ex is TimeoutException)
				{
					this.MealRequestNoPartnerResponseElapsedTime += 15;
					int minutes = (TimeSpan.FromSeconds(this.MealRequestNoPartnerResponseElapsedTime)).Minutes;

					bool keepWaiting = minutes < 3;

					Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(() =>
					{
						string minutesString = string.Empty;

						if (minutes >= 1)
						{
							minutesString = minutes.ToString();
							if (this.MealRequestNoPartnerResponseElapsedTime % 60 == 30)
							{
								minutesString += ".5";
							}
							else if ((this.MealRequestNoPartnerResponseElapsedTime - 15) > 0 && (this.MealRequestNoPartnerResponseElapsedTime - 15) % 60 == 30)
							{
								minutesString += ".5";
							}
						}

						if (keepWaiting)
						{
							string replacementMessage = !string.IsNullOrEmpty(minutesString) ? $"{minutesString} minute(s)" : $"{this.MealRequestNoPartnerResponseElapsedTime} seconds";

							string message = "{0} " + GetString(Resource.String.MealRequestCancelOption);

							if (this.MealRequestDialog == null)
							{
								this.MealRequestDialog = new CustomAlertDialog(this, String.Format(message, "15 seconds"), cancelAnimation: false);
								this.MealRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.Cancel), new MealAlertDialogListener(this, Enums.MealRequestStatus.UserCanceled));
								this.MealRequestDialog.SetCancelable(false);
								this.MealRequestDialog.Show();
							}
							else
							{
								if (this.MealRequestDialog.IsShowing)
								{
									this.MealRequestDialog.SetMessageAndAnimation(string.Format(message, replacementMessage), cancelAnimation: false);
								}
								else
								{
									this.MealRequestDialog.SetMessageAndAnimation(string.Format(message, "15 seconds"), cancelAnimation: false);
									this.MealRequestDialog.Show();
								}
							}
						}
						//After 3 minutes do not let the user wait any more - prom cancel dialog
						else
						{
							if (this.MealRequestDialog == null)
							{
								this.MealRequestDialog = new CustomAlertDialog(this, string.Empty, cancelAnimation: true);
							}

							this.MealRequestDialog.SetMessageAndResetAnimation(GetString(Resource.String.MealRequestStuffNotAvailable));

							Button positiveButton = this.MealRequestDialog.GetButton((int)DialogButtonType.Positive);
							this.MealRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), new MealAlertDialogListener(this, Enums.MealRequestStatus.UserCanceled));
							if (positiveButton != null)
							{
								positiveButton.Text = GetString(Resource.String.OK);
							}

							this.MealRequestDialog.SetCancelable(false);
							this.MealRequestDialog.Show();
						}
					});

					if (keepWaiting)
					{
						return this.MealRequestObservable;
					}
					else
					{
						DisposeFirebaseSubscriptions();
						DisposeMealRequestSubscriptions();

						return Observable.Empty<MealRequest>();
					}
				}
				else
				{
					DisposeFirebaseSubscriptions();
					DisposeMealRequestSubscriptions();

					return Observable.Empty<MealRequest>();
				}
			};

			this.MealRequestObservable = this.MealRequestSubject.AsObservable()
				.Timeout(TimeSpan.FromSeconds(15))
				.Catch(timeoutExceptionHandler);

			this.MealRequestSubscription = this.MealRequestObservable.
				ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (response) =>
				{
					//Hide any timeout pop ups 
					if (this.MealRequestDialog == null)
					{
						this.MealRequestDialog = new CustomAlertDialog(this, string.Empty, cancelAnimation: true);
					}

					if (response.Status == Enums.MealRequestStatus.Received)
					{

					}
					else if (response.Status == Enums.MealRequestStatus.Accepted)
					{
						DisposeFirebaseSubscriptions();
						DisposeMealRequestSubscriptions();

						this.MealRequestDialog.SetMessageAndAnimation(GetString(Resource.String.MealRequestAccepted), cancelAnimation: true);
						Button positiveButton = this.MealRequestDialog.GetButton((int)DialogButtonType.Positive);
						this.MealRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), new MealAlertDialogListener(this, Enums.MealRequestStatus.Accepted));
						if (positiveButton != null)
						{
							positiveButton.Text = GetString(Resource.String.OK);
						}
						this.MealRequestDialog.Show();
					}
					else if (response.Status == Enums.MealRequestStatus.Declined)
					{
						DisposeFirebaseSubscriptions();
						DisposeMealRequestSubscriptions();

						this.MealRequestDialog.SetMessageAndAnimation(GetString(Resource.String.MealRequestDeclined), cancelAnimation: true);
						this.MealRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), new MealAlertDialogListener(this, Enums.MealRequestStatus.Declined));
						Button positiveButton = this.MealRequestDialog.GetButton((int)DialogButtonType.Positive);
						if (positiveButton != null)
						{
							positiveButton.Text = GetString(Resource.String.OK);
						}
						this.MealRequestDialog.Show();
					}
				});
		}

		public async void HandleMealRequestDialogSelection(Enums.MealRequestStatus action)
		{
			//Pressed Ok! when the stuff accepted the request
			if (action == Enums.MealRequestStatus.Accepted)
			{
				string currentFirebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();

				Intent paymentActivityIntent = new Intent(Application.Context, typeof(StripePaymentActivity));
				paymentActivityIntent.PutExtra("RequestKey", this.MealRequest.Key);
				paymentActivityIntent.PutExtra("RequestType", Enums.PaymentType.MealRequest);
				paymentActivityIntent.PutExtra("FirebaseUserToken", currentFirebaseUserToken);
				paymentActivityIntent.PutExtra("PaymentAmount", this.MealRequest.Total);
				paymentActivityIntent.PutExtra("ClosePaymentAfterResponse", false.ToString());

				StartActivity(paymentActivityIntent);
			}
			else if (action == Enums.MealRequestStatus.UserCanceled)
			{
				//Pressed Cancel - do not wait any more and cancel the request
				DisposeFirebaseSubscriptions();

				//Update the status of the meal request to canceled
				if (!string.IsNullOrEmpty(this.MealRequest.Key))
				{
					FirebaseMealRequestUpdateStatusTask cancelRequestTransferTask = new FirebaseMealRequestUpdateStatusTask(this.MealRequest.Key, HotelApplication.Instance.InstallationId, Enums.MealRequestStatus.UserCanceled);
					cancelRequestTransferTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
				}

				this.MealRequestNoPartnerResponseElapsedTime = default(int);

				DisposeMealRequestSubscriptions();

				this.orderSubmitProgressBar.Visibility = ViewStates.Gone;
			}
			else if (action == Enums.MealRequestStatus.Declined)
			{
				//The stuff denied the request
			}

			this.MealRequestDialog?.Dismiss();
			this.MealRequestDialog = null;
		}

		private void HandleMealRequestStatusChange(string status, string key)
		{
			MealRequest mealRequestModel = MealRequestModelsFactory.FromFirebaseObject(status, key);

			MealRequest.Status = mealRequestModel.Status;

			if (mealRequestModel.Status == Enums.MealRequestStatus.Received)
			{

			}
			else
			{
				this.orderSubmitProgressBar.Visibility = ViewStates.Gone;
				this.MealRequestSubject.OnNext(mealRequestModel);
			}
		}

		protected override void OnStop()
		{
			CancelCurrentMealRequest();
			DisposeSubscriptions();
			base.OnStop();
		}

		protected override void OnResume()
		{
			Init();
			base.OnResume();
		}

		protected override void OnSaveInstanceState(Bundle outState)
		{
			Bundle existingExtras = this.Intent?.Extras ?? new Bundle();
			this.Intent?.PutExtras(existingExtras);
			base.OnSaveInstanceState(outState);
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

		private void CancelCurrentMealRequest()
		{
			if (this.MealRequest?.Status != Enums.MealRequestStatus.Received)
				return;

			//Update the status of the service request to canceled
			if (!string.IsNullOrEmpty(this.MealRequest?.Key))
			{
				FirebaseMealRequestUpdateStatusTask cancelRequestTransferTask = new FirebaseMealRequestUpdateStatusTask(this.MealRequest.Key, HotelApplication.Instance.InstallationId, Enums.MealRequestStatus.UserCanceled);
				cancelRequestTransferTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
			}
		}

		private class GetMealMenuTask : AsyncTask
		{
			private WeakReference<MealRequestBasketActivity> weakActivity;
			private MealMenu mealMenuModel;
			private string message;

			public GetMealMenuTask(MealRequestBasketActivity activity)
			{
				this.weakActivity = new WeakReference<MealRequestBasketActivity>(activity);
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());
				Task<HttpResponseMessage> getModelsTask = httpClient.GetAsync(Urls.GetMealMenuUrl());

				Func<Task> getMealMenuModel = async () =>
				{
					HttpResponseMessage resultsResponse = await getModelsTask;
					this.mealMenuModel = JsonConvert.DeserializeObject<MealMenu>(resultsResponse.Content.ReadAsStringAsync().Result);
				};

				try
				{
					getMealMenuModel().Wait();
				}
				catch (Exception ex)
				{
					this.weakActivity.TryGetTarget(out MealRequestBasketActivity activity);
					if (activity != null)
					{
						//No internet connection
						if (ex.InnerException is Java.Net.UnknownHostException)
						{
							this.message = activity.GetString(Resource.String.no_internet_error);
						}
						//Any other error
						else
						{
							this.message = activity.GetString(Resource.String.general_error);
						}
					}
				}
				return null;
			}

			protected override void OnPostExecute(Java.Lang.Object result)
			{
				this.weakActivity.TryGetTarget(out MealRequestBasketActivity activity);
				activity?.HandleMealMenuSubmitWithLatestMealMenuModel(this.mealMenuModel, this.message);
			}
		}

		private class PostMealRequestNotificationTask : AsyncTask
		{
			private string key;

			public PostMealRequestNotificationTask(string key)
			{
				this.key = key;
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

				Func<Task> addTokensToHeader = async () =>
				{
					string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
					httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);
				};

				addTokensToHeader().Wait();

				Task<HttpResponseMessage> sendTransferRequestNotificationToPartner = httpClient.GetAsync(Urls.GetMealRequestNotificationToPartnerUrl(this.key));

				Func<Task> SendNotification = async () =>
				{
					await sendTransferRequestNotificationToPartner;
				};

				SendNotification();

				return null;
			}
		}

		private class FirebaseMealRequestsPostTask : AsyncTask
		{
			private WeakReference<MealRequestBasketActivity> weekActivity;
			private MealRequest mealRequestModel;
			private string newMealRequestKey;

			public FirebaseMealRequestsPostTask(MealRequestBasketActivity activity, MealRequest model)
			{
				this.weekActivity = new WeakReference<MealRequestBasketActivity>(activity);
				this.mealRequestModel = model;
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				try
				{
					DatabaseReference databaseReference = ServicesProvider.FirebaseClient.Instance.GetReference("MealRequests").Push();

					HashMap haspMapModel = MealRequestModelsFactory.MealRequestToHashMap(this.mealRequestModel);

					string reservationCode = null;
					string email = string.Empty;
					string roomNumber = string.Empty;

					Func<Task> GetReservationCode = async () =>
					{
						reservationCode = await Xamarin.Essentials.SecureStorage.GetAsync("ReservationCode");
						email = await Xamarin.Essentials.SecureStorage.GetAsync("Email");
						roomNumber = await Xamarin.Essentials.SecureStorage.GetAsync("RoomNumber");
					};

					GetReservationCode().Wait();

					haspMapModel.Put("RoomNumber", int.Parse(roomNumber));
					haspMapModel.Put("ReservationCode", reservationCode);

					string userIdentifier = !string.IsNullOrEmpty(roomNumber)
						? $"Room Number:{roomNumber} {(string.IsNullOrEmpty(email) ? "" : $" ({email})")}"
						: $"Email: {email}";

					haspMapModel.Put("UserIdentifier", userIdentifier);

					databaseReference.SetValue(haspMapModel);

					this.newMealRequestKey = databaseReference.Key;

					return null;
				}
				catch (Exception ex)
				{
					Crashes.TrackError(ex);
					return null;
				}
			}

			protected override void OnPostExecute(Java.Lang.Object result)
			{
				this.weekActivity.TryGetTarget(out MealRequestBasketActivity activity);
				activity?.HandleFirebaseMealRequestResponse(this.newMealRequestKey);
			}
		}

		private class FirebaseMealRequestStatusChangeListener : Java.Lang.Object, IValueEventListener
		{
			private WeakReference<MealRequestBasketActivity> weakActivity;
			private string key;

			public FirebaseMealRequestStatusChangeListener(MealRequestBasketActivity activity, string key)
			{
				this.weakActivity = new WeakReference<MealRequestBasketActivity>(activity);
				this.key = key;
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnDataChange(DataSnapshot snapshot)
			{
				this.weakActivity.TryGetTarget(out MealRequestBasketActivity activity);
				activity?.HandleMealRequestStatusChange(snapshot.Value.ToString(), this.key);
			}
		}

		private class MealAlertDialogListener : Java.Lang.Object, IDialogInterfaceOnClickListener
		{
			private WeakReference<MealRequestBasketActivity> weakActivity;
			private Enums.MealRequestStatus action;

			public MealAlertDialogListener(MealRequestBasketActivity activity, Enums.MealRequestStatus action)
			{
				this.weakActivity = new WeakReference<MealRequestBasketActivity>(activity);
				this.action = action;
			}

			public void OnClick(IDialogInterface dialog, int which)
			{
				this.weakActivity.TryGetTarget(out MealRequestBasketActivity activity);
				activity?.HandleMealRequestDialogSelection(this.action);
			}
		}

		private class FirebaseMealRequestUpdateStatusTask : AsyncTask
		{
			private Enums.MealRequestStatus status;
			private string key;
			private string installationId;

			public FirebaseMealRequestUpdateStatusTask(string key, string installId, Enums.MealRequestStatus newStatus)
			{
				this.status = newStatus;
				this.installationId = installId;
				this.key = key;
			}
			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				try
				{
					DatabaseReference itemRef = ServicesProvider.FirebaseClient.Instance.GetReference("MealRequests").Child(this.key);
					Dictionary<string, Object> updateData = new Dictionary<string, Java.Lang.Object>
					{
						{"Status", (int) this.status},
						{"InstallationId_Status", $"{this.installationId}_{(int) this.status}"}
					};
					itemRef.UpdateChildren(updateData);
				}
				catch (Exception ex)
				{
					Crashes.TrackError(ex);
				}

				return null;
			}
		}
	}
}