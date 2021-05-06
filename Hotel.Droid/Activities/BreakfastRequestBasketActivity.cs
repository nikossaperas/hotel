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
using Hotel.Droid.CustomViews;
using Android.Content;
using AndroidX.Core.App;
using Hotel.Droid.Listeners;

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class BreakfastRequestBasketActivity : AbstractActivity, IBreakfastActivity
	{
		private RecyclerView BreakfastItemsRecycler { get; set; }
		private ProgressBar BreakfastSubmitProgressBar { get; set; }
		private TextInputEditText NotesEditText { get; set; }
		private BreakfastRequest BreakfastRequest { get; set; }
		private Button BreakfastSubmitButton { get; set; }
		private GetBreakfastMenuTask GetMenuTask { get; set; }
		private ClickRegulator SubmitBreakfastRequestClickRegulator { get; set; }
		private ProgressBar BreakfastMenuProgressBar { get; set; }
		private IDisposable BasketSubscription { get; set; }
		private DatabaseReference FirebaseBreakfastRequestStatusDatabaseReference { get; set; }
		private IValueEventListener FirebaseBreakfastRequestStatusChangeEventListener { get; set; }
		private Subject<BreakfastRequest> BreakfastRequestSubject { get; set; }
		private IObservable<BreakfastRequest> BreakfastRequestObservable { get; set; }
		private IDisposable BreakfastRequestSubscription { get; set; }
		private CustomAlertDialog BreakfastRequestDialog;
		private int BreakfastRequestNoPartnerResponseElapsedTime = default(int);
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
			BreakfastGetMenuStartLoading();

			//Make an Async call to get the model from the server
			this.GetMenuTask = new GetBreakfastMenuTask(this);
			this.GetMenuTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		private void BindSubscriptions()
		{
			this.SubmitBreakfastRequestClickRegulator = new ClickRegulator();
			this.BreakfastSubmitButton.Click += BreakfastSubmitButton_Click;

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
		}

		private void BreakfastSubmitButton_Click(object sender, EventArgs e)
		{
			if (this.SubmitBreakfastRequestClickRegulator.GetAndSet(nameof(BreakfastSubmitButton_Click)))
				return;

			SubmitBreakfastRequest();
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

		protected override void OnDestroy()
		{
			(this.BreakfastItemsRecycler?.GetAdapter() as IHotelAdapter)?.Destroy();
			this.BreakfastItemsRecycler?.GetAdapter()?.Dispose();
			this.BreakfastItemsRecycler?.SetAdapter(null);
			base.OnDestroy();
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

			BreakfastGetMenuStopLoading();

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

		private void SubmitBreakfastRequest()
		{
			MainThread.BeginInvokeOnMainThread(() =>
			{
				BreakfastSubmitRequestButtonStartLoading();
			});

			string notes = this.NotesEditText.Text;

			Task.Run(async () =>
			{
				string appCenterInstallId = HotelApplication.Instance.InstallationId;
				string reservationCode = (await SecureStorage.GetAsync("ReservationCode")).ToString();
				string roomNumber = (await SecureStorage.GetAsync("RoomNumber")).ToString();
				string email = (await SecureStorage.GetAsync("Email")).ToString();
				string userIdentifier = Utils.GetUserIdentifier(roomNumber, email);

				this.BreakfastRequest = BreakfastRequestModelFactory.NewBreakfastRequest(appCenterInstallId, reservationCode, int.Parse(roomNumber), userIdentifier, notes, ServicesProvider.BreakfastRequestBasket.GetBasketItems());

				string breakfastRequestKey = null;
				bool refreshMenu = false;
				bool isRealTime = false;
				bool successResult = false;
				try
				{
					using (HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler()))
					{
						string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
						httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

						string jsonContent = JsonConvert.SerializeObject(this.BreakfastRequest);
						StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

						HttpResponseMessage breakfastRequestResultsResponse = await httpClient.PostAsync(Urls.GetPostBreakfastRequestUrl(), content);

						if (breakfastRequestResultsResponse.IsSuccessStatusCode)
						{
							string breakfastRequestResultJsonString = breakfastRequestResultsResponse.Content.ReadAsStringAsync().Result;
							SubmitBreakfastRequestResult submitBreakfastRequestResult = (JsonConvert.DeserializeObject<SubmitBreakfastRequestResult>(breakfastRequestResultJsonString));
							breakfastRequestKey = submitBreakfastRequestResult?.Key;
							refreshMenu = submitBreakfastRequestResult?.MenuChanged ?? false;
							successResult = true;
						}

						//Check the Cache first for the Hotelconfiguration object - if not exists make the web request and store it
						string hotelConfigurationJsonString = ServicesProvider.Cache.Get(Enums.CacheItem.HotelConfiguration.ToString());
						if (string.IsNullOrEmpty(hotelConfigurationJsonString))
						{
							HttpResponseMessage isRealTimeResultResponse = await httpClient.GetAsync(Urls.GetHotelConfiguration());
							if (isRealTimeResultResponse.IsSuccessStatusCode)
							{
								hotelConfigurationJsonString = await isRealTimeResultResponse.Content.ReadAsStringAsync();
								ServicesProvider.Cache.Set(Enums.CacheItem.HotelConfiguration.ToString(), hotelConfigurationJsonString, TimeSpan.MaxValue);
							}
						}

						if (!string.IsNullOrEmpty(hotelConfigurationJsonString))
						{
							HotelConfiguration servicesConfiguration = JsonConvert.DeserializeObject<HotelConfiguration>(hotelConfigurationJsonString);
							servicesConfiguration.ServicesConfiguration.TryGetValue(Enums.RoomServices.Breakfast.ToString(), out bool isRelaTimeValue);
							isRealTime = isRelaTimeValue;
						}
					}
				}
				catch (Exception ex)
				{
					Crashes.TrackError(ex);
				}

				HandleServiceRequestResponse(successResult, isRealTime, breakfastRequestKey, refreshMenu);
			});
		}

		private void HandleServiceRequestResponse(bool isSuccess, bool isRealTime, string breakfastRequestKey, bool refreshMenu)
		{
			if (!isSuccess || string.IsNullOrEmpty(breakfastRequestKey))
			{
				MainThread.BeginInvokeOnMainThread(() =>
				{
					BreakfastSubmitRequestButtonStopLoading();
					UIHelper.ShowSnackBar(this, this.GetString(Resource.String.general_error_message), Snackbar.LengthShort);
					this.BreakfastRequestNoPartnerResponseElapsedTime = default(int);
					this.SubmitBreakfastRequestClickRegulator.Reset(nameof(BreakfastSubmitButton_Click));
				});
			}
			else
			{
				if (!string.IsNullOrEmpty(breakfastRequestKey))
				{
					this.BreakfastRequest.Key = breakfastRequestKey;
					this.BreakfastRequest.Status = isRealTime ? Enums.BasicServiceRequestsStatus.Received : Enums.BasicServiceRequestsStatus.Keep;

					if (isRealTime)
					{
						MainThread.BeginInvokeOnMainThread(() =>
						{
							CreateServiceRequestSubscription();
						});

						//Subscribe to Firebase to listen for updates on the Service Request
						//Any update comes push it to the local subject!
						if (this.FirebaseBreakfastRequestStatusChangeEventListener != null)
							this.FirebaseBreakfastRequestStatusDatabaseReference?.RemoveEventListener(this.FirebaseBreakfastRequestStatusChangeEventListener);

						this.FirebaseBreakfastRequestStatusDatabaseReference = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetCollectionName(Enums.RoomServices.Breakfast)).Child(breakfastRequestKey).Child("Status");

						this.FirebaseBreakfastRequestStatusChangeEventListener = new FirebaseBreakfastRequestStatusChangeListener(this, breakfastRequestKey);
						this.FirebaseBreakfastRequestStatusDatabaseReference.AddValueEventListener(this.FirebaseBreakfastRequestStatusChangeEventListener);
					}
					else
					{
						string message = $"{this.GetString(Resource.String.general_thank_you_message)} \n{Constants.HotelName} {this.GetString(Resource.String.WillBeNotifiedForYourKeepRequest)}";

						bool arePushNotificationsEnabled = NotificationManagerCompat.From(this).AreNotificationsEnabled();
						if (arePushNotificationsEnabled)
						{
							MainThread.BeginInvokeOnMainThread(() =>
							{
								BreakfastSubmitRequestButtonStopLoading();
								UIHelper.ShowAlert(this, message);
							});
						}
						else
						{
							message += "\n\n" + string.Format(this.GetString(Resource.String.EnablePushNotifications), Constants.HotelName);

							MainThread.BeginInvokeOnMainThread(() =>
							{
								BreakfastSubmitRequestButtonStopLoading();
								AlertDialog alertDialog = UIHelper.GetAlert(this, Constants.HotelName, message);

								AlertDialogListener alertDialogListener = new AlertDialogListener(alertDialog);
								alertDialogListener.SetAfterDismissAction(() =>
								{
									//navigate to the notification setting page to remind the user to check the option
									GoToNotificationSettings(HotelApplication.Context);
								});

								alertDialog?.SetButton((int)DialogButtonType.Positive, "OK", alertDialogListener);
								alertDialog?.Show();
							});
						}
					}
				}
				else
				{
					if (refreshMenu)
					{
						DisposeSubscriptions();
						Init();

						BreakfastSubmitRequestButtonStopLoading();
						this.SubmitBreakfastRequestClickRegulator.Reset(nameof(BreakfastSubmitButton_Click));

						UIHelper.ShowSnackBar(this, this.GetString(Resource.String.BreakfastSubmitReviewBasket), Snackbar.LengthShort);
					}
				}
			}
		}

		private void BreakfastSubmitRequestButtonStopLoading()
		{
			this.BreakfastSubmitProgressBar.Visibility = ViewStates.Gone;
		}

		private void BreakfastSubmitRequestButtonStartLoading()
		{
			this.BreakfastSubmitProgressBar.Visibility = ViewStates.Visible;
		}

		private void BreakfastGetMenuStopLoading()
		{
			this.BreakfastMenuProgressBar.Visibility = ViewStates.Gone;
		}

		private void BreakfastGetMenuStartLoading()
		{
			this.BreakfastMenuProgressBar.Visibility = ViewStates.Visible;
		}

		public void GoToNotificationSettings(Context context)
		{
			String packageName = context.PackageName;

			try
			{
				Intent intent = new Intent();
				if (Build.VERSION.SdkInt > BuildVersionCodes.O)
				{
					intent.SetAction(Android.Provider.Settings.ActionAppNotificationSettings);
					intent.PutExtra(Android.Provider.Settings.ExtraAppPackage, packageName);
					intent.AddFlags(ActivityFlags.NewTask);
				}
				else if (Build.VERSION.SdkInt == BuildVersionCodes.O)
				{
					intent.SetAction(Android.Provider.Settings.ActionAppNotificationSettings);
					intent.PutExtra("android.provider.extra.APP_PACKAGE", packageName);
				}
				else if (Build.VERSION.SdkInt >= BuildVersionCodes.Lollipop)
				{
					intent.SetAction("android.settings.APP_NOTIFICATION_SETTINGS");
					intent.PutExtra("app_package", packageName);
					intent.PutExtra("app_uid", context.ApplicationInfo.Uid);
				}
				else
				{
					return;
				}

				StartActivity(intent);
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
		}

		private void CreateServiceRequestSubscription()
		{
			DisposeServiceRequestSubscriptions();

			this.BreakfastRequestSubject = new Subject<BreakfastRequest>();

			Func<Exception, IObservable<BreakfastRequest>> timeoutExceptionHandler = (ex) =>
			{
				if (ex is TimeoutException)
				{
					this.BreakfastRequestNoPartnerResponseElapsedTime += 15;
					int minutes = (TimeSpan.FromSeconds(this.BreakfastRequestNoPartnerResponseElapsedTime)).Minutes;

					bool keepWaiting = minutes < 3;

					MainThread.BeginInvokeOnMainThread(() =>
					{
						string minutesString = string.Empty;

						if (minutes >= 1)
						{
							minutesString = minutes.ToString();
							if (this.BreakfastRequestNoPartnerResponseElapsedTime % 60 == 30)
							{
								minutesString += ".5";
							}
							else if ((this.BreakfastRequestNoPartnerResponseElapsedTime - 15) > 0 && (this.BreakfastRequestNoPartnerResponseElapsedTime - 15) % 60 == 30)
							{
								minutesString += ".5";
							}
						}

						if (keepWaiting)
						{
							string replacementMessage = !string.IsNullOrEmpty(minutesString) ? $"{minutesString} minute(s)" : $"{this.BreakfastRequestNoPartnerResponseElapsedTime} seconds";

							string message = "\n{0} " + GetString(Resource.String.BasicServiceRequestCancelOption);

							if (this.BreakfastRequestDialog == null)
							{
								this.BreakfastRequestDialog = new CustomAlertDialog(this, string.Format(message, "15 seconds"), cancelAnimation: false);
								this.BreakfastRequestDialog.SetButton((int)DialogButtonType.Negative, GetString(Resource.String.Keep), new BreakfastRequestAlertDialogListener(this, Enums.BasicServiceRequestsStatus.Keep));
								this.BreakfastRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.Discard), new BreakfastRequestAlertDialogListener(this, Enums.BasicServiceRequestsStatus.UserCanceled));
								this.BreakfastRequestDialog.SetCancelable(false);
								this.BreakfastRequestDialog.Show();
							}
							else
							{
								if (this.BreakfastRequestDialog.IsShowing)
								{
									this.BreakfastRequestDialog.SetMessageAndAnimation(string.Format(message, replacementMessage), cancelAnimation: false);
								}
								else
								{
									this.BreakfastRequestDialog.SetMessageAndAnimation(string.Format(message, "15 seconds"), cancelAnimation: false);
									this.BreakfastRequestDialog.Show();
								}
							}
						}
						//After 3 minutes do not let the user wait any more - promt cancel dialog
						else
						{
							if (this.BreakfastRequestDialog == null)
							{
								this.BreakfastRequestDialog = new CustomAlertDialog(this, string.Empty, cancelAnimation: true);
								this.BreakfastRequestDialog.SetButton((int)DialogButtonType.Negative, GetString(Resource.String.Keep), new BreakfastRequestAlertDialogListener(this, Enums.BasicServiceRequestsStatus.Keep));
								this.BreakfastRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.Discard), new BreakfastRequestAlertDialogListener(this, Enums.BasicServiceRequestsStatus.UserCanceled));
								this.BreakfastRequestDialog.SetCancelable(false);
							}

							this.BreakfastRequestDialog.SetMessageAndResetAnimation(GetString(Resource.String.BasicServiceStuffNotAvailable));

							this.BreakfastRequestDialog.Show();
						}
					});

					if (keepWaiting)
					{
						return this.BreakfastRequestObservable;
					}
					else
					{
						DisposeFirebaseSubscriptions();
						DisposeServiceRequestSubscriptions();

						return Observable.Empty<BreakfastRequest>();
					}
				}
				else
				{
					DisposeFirebaseSubscriptions();
					DisposeServiceRequestSubscriptions();

					return Observable.Empty<BreakfastRequest>();
				}
			};

			this.BreakfastRequestObservable = this.BreakfastRequestSubject.AsObservable()
				.Timeout(TimeSpan.FromSeconds(15))
				.Catch(timeoutExceptionHandler);

			this.BreakfastRequestSubscription = this.BreakfastRequestObservable.
				ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (response) =>
				{
					//Hide any timeout pop ups 
					if (this.BreakfastRequestDialog == null)
					{
						this.BreakfastRequestDialog = new CustomAlertDialog(this, string.Empty, cancelAnimation: true);
					}

					if (response.Status == Enums.BasicServiceRequestsStatus.Accepted)
					{
						DisposeFirebaseSubscriptions();
						DisposeServiceRequestSubscriptions();

						this.BreakfastRequestDialog.SetMessageAndAnimation("Hotel stuff accepted your request!", cancelAnimation: true);
						Button negativeButton = this.BreakfastRequestDialog.GetButton((int)DialogButtonType.Negative);
						if (negativeButton != null)
							negativeButton.Visibility = ViewStates.Gone;

						Button positiveButton = this.BreakfastRequestDialog.GetButton((int)DialogButtonType.Positive);
						this.BreakfastRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), new BreakfastRequestAlertDialogListener(this, Enums.BasicServiceRequestsStatus.Accepted));
						if (positiveButton != null)
							positiveButton.Text = GetString(Resource.String.OK);

						this.BreakfastRequestDialog.SetAnimationAndPlay("requested_service_accepted.json");

						this.BreakfastRequestDialog.Show();
					}
					else if (response.Status == Enums.BasicServiceRequestsStatus.Received)
					{

					}
					else if (response.Status == Enums.BasicServiceRequestsStatus.Declined)
					{
						DisposeFirebaseSubscriptions();
						DisposeServiceRequestSubscriptions();

						this.BreakfastRequestDialog.SetMessageAndAnimation("Hotel stuff declined your request", cancelAnimation: true);

						Button negativeButton = this.BreakfastRequestDialog.GetButton((int)DialogButtonType.Negative);
						if (negativeButton != null)
							negativeButton.Visibility = ViewStates.Gone;

						Button positiveButton = this.BreakfastRequestDialog.GetButton((int)DialogButtonType.Positive);
						this.BreakfastRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), new BreakfastRequestAlertDialogListener(this, Enums.BasicServiceRequestsStatus.Declined));
						if (positiveButton != null)
							positiveButton.Text = GetString(Resource.String.OK);

						this.BreakfastRequestDialog.SetAnimationAndPlay("requested_service_declined.json");

						this.BreakfastRequestDialog.Show();
					}
				});
		}

		public void HandleServiceRequestStatusChange(string status, string key)
		{
			BreakfastRequest serviceModel = BreakfastRequestModelFactory.FromStatusAndKey(status, key);

			this.BreakfastRequest.Status = serviceModel.Status;
			this.BreakfastRequest.Key = serviceModel.Key;

			if (this.BreakfastRequest.Status == Enums.BasicServiceRequestsStatus.Received || this.BreakfastRequest.Status == Enums.BasicServiceRequestsStatus.SystemCanceled)
			{

			}
			else
			{
				BreakfastSubmitRequestButtonStopLoading();
				this.BreakfastRequestSubject?.OnNext(serviceModel);
			}
		}

		public void HandleBreakfastRequestDialogSelection(Enums.BasicServiceRequestsStatus action)
		{
			//Pressed Ok! when the stuff accepted the request
			if (action == Enums.BasicServiceRequestsStatus.Accepted)
			{
				ServicesProvider.BreakfastRequestBasket.ClearBasket();
				ServicesProvider.BreakfastRequestBasket.CompleteBreakfastRequest();
				this.Finish();
			}
			else if (action == Enums.BasicServiceRequestsStatus.Keep)
			{
				//Pressed Cancel - do not wait any more and set the Status of the request to Keep
				DisposeFirebaseSubscriptions();

				//Update the status of the service request to Keep
				if (!string.IsNullOrEmpty(this.BreakfastRequest.Key))
				{
					Task.Run(async () =>
					{
						bool success = await UpdateServiceStatusAsync(this.BreakfastRequest.Key, Utils.GetCollectionName(Enums.RoomServices.Breakfast), Enums.BasicServiceRequestsStatus.Keep);
						if (success)
						{
							if (!UIHelper.IsActivityVisible(this))
								return;

							MainThread.BeginInvokeOnMainThread(() =>
							{
								//Show Snack Bar
								UIHelper.ShowSnackBar(this, $"{Constants.HotelName} {this.GetString(Resource.String.WillBeNotifiedForYourKeepRequest)}", Snackbar.LengthLong, this.ParentView);
							});
						}
					});
				}

				this.BreakfastRequestNoPartnerResponseElapsedTime = default(int);

				DisposeServiceRequestSubscriptions();

				BreakfastSubmitRequestButtonStopLoading();
			}
			else if (action == Enums.BasicServiceRequestsStatus.UserCanceled)
			{
				//Pressed Cancel - do not wait any more and cancel the request
				DisposeFirebaseSubscriptions();

				//Update the status of the service request to canceled
				if (!string.IsNullOrEmpty(this.BreakfastRequest.Key))
				{
					UpdateServiceStatus(Utils.GetCollectionName(Enums.RoomServices.Breakfast), Enums.BasicServiceRequestsStatus.UserCanceled);
				}

				this.BreakfastRequestNoPartnerResponseElapsedTime = default(int);

				DisposeServiceRequestSubscriptions();

				BreakfastSubmitRequestButtonStopLoading();
			}
			else if (action == Enums.BasicServiceRequestsStatus.Declined)
			{
				//The stuff denied the request
				BreakfastSubmitRequestButtonStopLoading();
			}

			this.SubmitBreakfastRequestClickRegulator.Reset(nameof(BreakfastSubmitButton_Click));

			this.BreakfastRequestDialog?.Dismiss();
			this.BreakfastRequestDialog = null;
		}

		private async Task<bool> UpdateServiceStatusAsync(string serviceKey, string serviceName, Enums.BasicServiceRequestsStatus newStatus)
		{
			try
			{
				using (HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler()))
				{
					string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
					httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

					string firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();
					httpClient.DefaultRequestHeaders.Add("FirebaseUserToken", firebaseUserToken);

					string url = Urls.GetBreakfastRequestStatusUpdateUrl(Utils.GetServiceType(serviceName), serviceKey, ((int)newStatus).ToString());

					HttpResponseMessage response = await httpClient.GetAsync(url);

					return response.IsSuccessStatusCode;
				}
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
				return false;
			}
		}

		private void CancelCurrentBreakfastRequest()
		{
			if (string.IsNullOrEmpty(this.BreakfastRequest?.Key) || this.BreakfastRequest?.Status != Enums.BasicServiceRequestsStatus.Received)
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

			this.BreakfastRequestObservable = null;

			this.BreakfastRequestSubscription?.Dispose();
			this.BreakfastRequestSubscription = null;
		}

		public void DisposeFirebaseSubscriptions()
		{
			if (FirebaseBreakfastRequestStatusChangeEventListener != null)
				FirebaseBreakfastRequestStatusDatabaseReference?.RemoveEventListener(FirebaseBreakfastRequestStatusChangeEventListener);

			FirebaseBreakfastRequestStatusChangeEventListener = null;
		}

		public void DisposeSubscriptions()
		{
			this.BreakfastSubmitButton.Click -= BreakfastSubmitButton_Click;

			this.GetMenuTask?.Cancel(true);
			this.GetMenuTask = null;

			this.BasketSubscription?.Dispose();
			this.BasketSubscription = null;

			DisposeServiceRequestSubscriptions();
			DisposeFirebaseSubscriptions();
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

		private class BreakfastRequestAlertDialogListener : Java.Lang.Object, IDialogInterfaceOnClickListener
		{
			private WeakReference<BreakfastRequestBasketActivity> weakActivity;
			private Enums.BasicServiceRequestsStatus action;

			public BreakfastRequestAlertDialogListener(BreakfastRequestBasketActivity activity, Enums.BasicServiceRequestsStatus action)
			{
				this.weakActivity = new WeakReference<BreakfastRequestBasketActivity>(activity);
				this.action = action;
			}

			public void OnClick(IDialogInterface dialog, int which)
			{
				this.weakActivity.TryGetTarget(out BreakfastRequestBasketActivity activity);
				activity?.HandleBreakfastRequestDialogSelection(this.action);
			}
		}
	}
}