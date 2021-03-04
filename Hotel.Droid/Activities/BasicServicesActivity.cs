using System;
using System.Net.Http;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Threading.Tasks;
using Android.OS;
using Android.Views;
using Android.Widget;
using System.Reactive.Concurrency;
using System.Threading;
using Android.Content;
using Firebase.Database;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Google.Android.Material.Snackbar;
using Hotel.Droid.CustomViews;
using Hotel.Droid.Factories;
using Hotel.Droid.Helpers;
using Hotel.Droid.Services;
using Java.Util;
using Microsoft.AppCenter.Crashes;
using Xamarin.Essentials;
using Object = Java.Lang.Object;
using Observable = System.Reactive.Linq.Observable;
using AndroidX.Core.App;
using Hotel.Droid.Listeners;

namespace Hotel.Droid.Activities
{
	public class BasicServicesActivity : AbstractActivity
	{
		public virtual string ServiceTitle { get; set; }
		public virtual string ServiceRequest { get; set; }
		public virtual string ServiceTitleText { get; set; }
		public virtual string GetActionData() { return null; }
		public virtual void InitializeServiceControls() { }

		public TextView ServiceTitleTextView { get; set; }
		public Button ServiceSubmitButton { get; set; }
		public ProgressBar ServiceProgressBar { get; set; }
		public Subject<BasicServiceRequest> ServiceRequestSubject { get; set; }

		private IDisposable serviceRequestClickObservable;
		private BasicServiceRequest serviceRequestModel;
		private IObservable<BasicServiceRequest> serviceRequestObservable;
		private IDisposable serviceRequestSubscription;
		private int serviceRequestNoPartnerResponseElapsedTime = default(int);
		private CustomAlertDialog serviceRequestDialog;

		private FirebaseServiceRequestsPostTask firebaseServiceRequestTask;
		private DatabaseReference firebaseStatusDatabaseReference;
		private IValueEventListener firebaseStatusChangeEventListener;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);

			InitializeServiceControls();
		}

		public virtual void ResetControls()
		{

		}

		private void Init()
		{
			this.ResetControls();

			this.ServiceProgressBar.Visibility = ViewStates.Gone;

			this.serviceRequestClickObservable = serviceRequestClickObservable ?? Observable.FromEventPattern(
					handler => this.ServiceSubmitButton.Click += handler,
					handler => this.ServiceSubmitButton.Click -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.Select(x => Observable.FromAsync(async () =>
				{
					await SubmitServiceRequest();
				}))
				.Concat()
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe();
		}

		public async Task SubmitServiceRequest()
		{
			if (this.ServiceProgressBar.Visibility == ViewStates.Visible)
				return;

			if (string.IsNullOrEmpty(this.GetActionData()))
				return;

			MainThread.BeginInvokeOnMainThread(ServiceRequestButtonStartLoading);

			if (!(await ServicesProvider.Account.ValidReservation()))
			{
				MainThread.BeginInvokeOnMainThread(() =>
				{
					ServiceRequestButtonStopLoading();
					UIHelper.ShowAlert(this, GetString(Resource.String.NotLoggedInText));
				});
			}
			else if (await ServicesProvider.Account.HasReservationExpired())
			{
				MainThread.BeginInvokeOnMainThread(() =>
				{
					ServiceRequestButtonStopLoading();
					UIHelper.ShowAlert(this, GetString(Resource.String.ExpiredReservation));
				});
			}
			else
			{
				if (ServicesProvider.FirebaseClient.User == null)
				{
					AbstractActivity currentActivity = HotelApplication.Instance.GetCurrentActivity();

					await ServicesProvider.FirebaseClient.Authorize();

					if (currentActivity == null || (currentActivity.IsFinishing || currentActivity.IsDestroyed))
						return;

					if (ServicesProvider.FirebaseClient.User == null)
					{
						MainThread.BeginInvokeOnMainThread(() =>
						{
							ServiceRequestButtonStopLoading();
							UIHelper.ShowAlert(this, GetString(Resource.String.general_error));
						});
					}
					else
					{
						MainThread.BeginInvokeOnMainThread(async () =>
						{
							await RequestService();
						});
					}
				}
				else
				{
					MainThread.BeginInvokeOnMainThread(async () =>
					{
						await RequestService();
					});
				}
			}
		}

		public async Task RequestService()
		{
			string appCenterInstallId = HotelApplication.Instance.InstallationId;

			string reservationCode = (await SecureStorage.GetAsync("ReservationCode")).ToString();
			string roomNumber = (await SecureStorage.GetAsync("RoomNumber")).ToString();
			string email = (await SecureStorage.GetAsync("Email")).ToString();
			string userIdentifier = Utils.GetUserIdentifier(roomNumber, email);

			string actionData = this.GetActionData();

			this.serviceRequestModel = BasicServiceRequestModelsFactory.NewServiceRequest(appCenterInstallId, reservationCode, int.Parse(roomNumber), userIdentifier, actionData);

			this.firebaseServiceRequestTask = new FirebaseServiceRequestsPostTask(this, this.serviceRequestModel, this.ServiceRequest);
			this.firebaseServiceRequestTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		public void HandleFirebaseServiceRequestResponse(bool isRealTime, string key)
		{
			//Send Notification to Service Request Partner
			var notificationTask = new PostBasicServiceRequestNotificationTask(Utils.GetServiceType(this.ServiceRequest), key);
			notificationTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);

			if (isRealTime)
			{
				CreateServiceRequestSubscription(key);

				//Subscribe to Firebase to listen for updates on the Service Request
				//Any update comes push it to the local subject!
				if (firebaseStatusChangeEventListener != null)
				{
					firebaseStatusDatabaseReference?.RemoveEventListener(firebaseStatusChangeEventListener);
				}

				firebaseStatusDatabaseReference = ServicesProvider.FirebaseClient.Instance.GetReference(this.ServiceRequest).Child(key).Child("Status");

				firebaseStatusChangeEventListener = new FirebaseServiceRequestStatusChangeListener(this, key);

				firebaseStatusDatabaseReference.AddValueEventListener(firebaseStatusChangeEventListener);
			}
			else
			{
				string message;
				if (string.IsNullOrEmpty(key))
				{
					message = this.GetString(Resource.String.general_error);
					MainThread.BeginInvokeOnMainThread(() =>
					{
						ServiceRequestButtonStopLoading();
						UIHelper.ShowAlert(this, message);
					});

				}
				else
				{
					message = $"{this.GetString(Resource.String.general_thank_you_message)} \n{Constants.HotelName} {this.GetString(Resource.String.WillBeNotifiedForYourKeepRequest)}";

					bool arePushNotificationsEnabled = NotificationManagerCompat.From(this).AreNotificationsEnabled();
					if (arePushNotificationsEnabled)
					{
						MainThread.BeginInvokeOnMainThread(() =>
						{
							ServiceRequestButtonStopLoading();
							UIHelper.ShowAlert(this, message);
						});
					}
					else
					{
						message += "\n\n" + string.Format(this.GetString(Resource.String.EnablePushNotifications), Constants.HotelName);

						MainThread.BeginInvokeOnMainThread(() =>
						{
							ServiceRequestButtonStopLoading();
							Android.App.AlertDialog alertDialog = UIHelper.GetAlert(this, Constants.HotelName, message);

							AlertDialogListener alertDialogListener = new AlertDialogListener(alertDialog);
							alertDialogListener.SetAfterDismissAction(() =>
							{
								//navigate to the notification setting page to remind the user to check the option
								GoToNotificationSettings(HotelApplication.Context);								
							});

							alertDialog?.SetButton((int)DialogButtonType.Positive, "OK", alertDialogListener);

							if (UIHelper.IsActivityVisible(this))
								alertDialog?.Show();
						});
					}
				}
			}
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

		private void CreateServiceRequestSubscription(string key)
		{
			DisposeServiceRequestSubscriptions();

			this.ServiceRequestSubject = new Subject<BasicServiceRequest>();
			this.serviceRequestModel.Key = key;

			Func<Exception, IObservable<BasicServiceRequest>> timeoutExceptionHandler = (ex) =>
			{
				if (ex is TimeoutException)
				{
					this.serviceRequestNoPartnerResponseElapsedTime += 15;
					int minutes = (TimeSpan.FromSeconds(this.serviceRequestNoPartnerResponseElapsedTime)).Minutes;

					bool keepWaiting = minutes < 3;

					MainThread.BeginInvokeOnMainThread(() =>
					{
						string minutesString = string.Empty;

						if (minutes >= 1)
						{
							minutesString = minutes.ToString();
							if (this.serviceRequestNoPartnerResponseElapsedTime % 60 == 30)
							{
								minutesString += ".5";
							}
							else if ((this.serviceRequestNoPartnerResponseElapsedTime - 15) > 0 && (this.serviceRequestNoPartnerResponseElapsedTime - 15) % 60 == 30)
							{
								minutesString += ".5";
							}
						}

						if (keepWaiting)
						{
							string replacementMessage = !string.IsNullOrEmpty(minutesString) ? $"{minutesString} minute(s)" : $"{this.serviceRequestNoPartnerResponseElapsedTime} seconds";

							string message = "\n{0} " + GetString(Resource.String.BasicServiceRequestCancelOption);

							if (this.serviceRequestDialog == null)
							{
								this.serviceRequestDialog = new CustomAlertDialog(this, string.Format(message, "15 seconds"), cancelAnimation: false);
								this.serviceRequestDialog.SetButton((int)DialogButtonType.Negative, GetString(Resource.String.Keep), new ServiceAlertDialogListener(this, Enums.BasicServiceRequestsStatus.Keep));
								this.serviceRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.Discard), new ServiceAlertDialogListener(this, Enums.BasicServiceRequestsStatus.UserCanceled));
								this.serviceRequestDialog.SetCancelable(false);
								this.serviceRequestDialog.Show();
							}
							else
							{
								if (this.serviceRequestDialog.IsShowing)
								{
									this.serviceRequestDialog.SetMessageAndAnimation(string.Format(message, replacementMessage), cancelAnimation: false);
								}
								else
								{
									this.serviceRequestDialog.SetMessageAndAnimation(string.Format(message, "15 seconds"), cancelAnimation: false);
									this.serviceRequestDialog.Show();
								}
							}
						}
						//After 3 minutes do not let the user wait any more - promt cancel dialog
						else
						{
							if (this.serviceRequestDialog == null)
							{
								this.serviceRequestDialog = new CustomAlertDialog(this, string.Empty, cancelAnimation: true);
								this.serviceRequestDialog.SetButton((int)DialogButtonType.Negative, GetString(Resource.String.Keep), new ServiceAlertDialogListener(this, Enums.BasicServiceRequestsStatus.Keep));
								this.serviceRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.Discard), new ServiceAlertDialogListener(this, Enums.BasicServiceRequestsStatus.UserCanceled));
								this.serviceRequestDialog.SetCancelable(false);
							}

							this.serviceRequestDialog.SetMessageAndResetAnimation(GetString(Resource.String.BasicServiceStuffNotAvailable));

							this.serviceRequestDialog.Show();
						}
					});

					if (keepWaiting)
					{
						return this.serviceRequestObservable;
					}
					else
					{
						DisposeFirebaseSubscriptions();
						DisposeServiceRequestSubscriptions();

						return Observable.Empty<BasicServiceRequest>();
					}
				}
				else
				{
					DisposeFirebaseSubscriptions();
					DisposeServiceRequestSubscriptions();

					return Observable.Empty<BasicServiceRequest>();
				}
			};

			this.serviceRequestObservable = this.ServiceRequestSubject.AsObservable()
				.Timeout(TimeSpan.FromSeconds(15))
				.Catch(timeoutExceptionHandler);

			this.serviceRequestSubscription = this.serviceRequestObservable.
				ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (response) =>
				{
					//Hide any timeout pop ups 
					if (this.serviceRequestDialog == null)
					{
						this.serviceRequestDialog = new CustomAlertDialog(this, string.Empty, cancelAnimation: true);
					}

					if (response.Status == Enums.BasicServiceRequestsStatus.Accepted)
					{
						DisposeFirebaseSubscriptions();
						DisposeServiceRequestSubscriptions();

						this.serviceRequestDialog.SetMessageAndAnimation("Hotel stuff accepted your request!", cancelAnimation: true);
						Button negativeButton = this.serviceRequestDialog.GetButton((int)DialogButtonType.Negative);
						if (negativeButton != null)
							negativeButton.Visibility = ViewStates.Gone;

						Button positiveButton = this.serviceRequestDialog.GetButton((int)DialogButtonType.Positive);
						this.serviceRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), new ServiceAlertDialogListener(this, Enums.BasicServiceRequestsStatus.Accepted));
						if (positiveButton != null)
							positiveButton.Text = GetString(Resource.String.OK);

						this.serviceRequestDialog.Show();
					}
					else if (response.Status == Enums.BasicServiceRequestsStatus.Received)
					{

					}
					else if (response.Status == Enums.BasicServiceRequestsStatus.Declined)
					{
						DisposeFirebaseSubscriptions();
						DisposeServiceRequestSubscriptions();

						this.serviceRequestDialog.SetMessageAndAnimation("Hotel stuff declined your request", cancelAnimation: true);

						Button negativeButton = this.serviceRequestDialog.GetButton((int)DialogButtonType.Negative);
						if (negativeButton != null)
							negativeButton.Visibility = ViewStates.Gone;

						Button positiveButton = this.serviceRequestDialog.GetButton((int)DialogButtonType.Positive);
						this.serviceRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), new ServiceAlertDialogListener(this, Enums.BasicServiceRequestsStatus.Declined));
						if (positiveButton != null)
							positiveButton.Text = GetString(Resource.String.OK);

						this.serviceRequestDialog.Show();
					}
				});
		}

		private void ServiceRequestButtonStopLoading()
		{
			this.ServiceProgressBar.Visibility = ViewStates.Gone;
		}

		private void ServiceRequestButtonStartLoading()
		{
			this.ServiceProgressBar.Visibility = ViewStates.Visible;
		}

		private void DisposeSubscriptions()
		{
			this.serviceRequestClickObservable?.Dispose();
			this.serviceRequestClickObservable = null;

			this.firebaseServiceRequestTask?.Cancel(true);
			this.firebaseServiceRequestTask = null;

			this.serviceRequestDialog?.Dismiss();

			DisposeServiceRequestSubscriptions();
			DisposeFirebaseSubscriptions();
		}

		private void DisposeServiceRequestSubscriptions()
		{
			this.firebaseServiceRequestTask?.Cancel(true);
			this.firebaseServiceRequestTask = null;

			this.ServiceRequestSubject?.Dispose();
			this.ServiceRequestSubject = null;

			this.serviceRequestObservable = null;

			this.serviceRequestSubscription?.Dispose();
			this.serviceRequestSubscription = null;
		}

		public void DisposeFirebaseSubscriptions()
		{
			if (firebaseStatusChangeEventListener != null)
				firebaseStatusDatabaseReference?.RemoveEventListener(firebaseStatusChangeEventListener);

			firebaseStatusChangeEventListener = null;
		}

		protected override void OnStop()
		{
			CancelCurrentServiceRequest();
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

		public void HandleServiceRequestStatusChange(string status, string key)
		{
			BasicServiceRequest serviceModel = BasicServiceRequestModelsFactory.FromStatusAndKey(status, key);

			this.serviceRequestModel.Status = serviceModel.Status;

			if (this.serviceRequestModel.Status == Enums.BasicServiceRequestsStatus.Received || this.serviceRequestModel.Status == Enums.BasicServiceRequestsStatus.SystemCanceled)
			{

			}
			else
			{
				this.ServiceProgressBar.Visibility = ViewStates.Gone;
				this.ServiceRequestSubject.OnNext(serviceRequestModel);
			}
		}

		public void HandleServiceRequestDialogSelection(Enums.BasicServiceRequestsStatus action)
		{
			//Pressed Ok! when the stuff accepted the request
			if (action == Enums.BasicServiceRequestsStatus.Accepted)
			{
				this.ResetControls();
			}
			else if (action == Enums.BasicServiceRequestsStatus.Keep)
			{
				//Pressed Cancel - do not wait any more and set the Status of the request to Keep
				DisposeFirebaseSubscriptions();

				//Update the status of the service request to Keep
				if (!string.IsNullOrEmpty(this.serviceRequestModel.Key))
				{
					Task.Run(async () =>
					{
						bool success = await UpdateServiceStatusAsync(this.serviceRequestModel.Key, this.ServiceRequest, Enums.BasicServiceRequestsStatus.Keep);
						if (success)
						{
							MainThread.BeginInvokeOnMainThread(() =>
							{
								//Show Snack Bar
								UIHelper.ShowSnackBar(this, $"{Constants.HotelName} {this.GetString(Resource.String.WillBeNotifiedForYourKeepRequest)}", Snackbar.LengthLong, this.ParentView);
							});
						}
					});
				}

				this.serviceRequestNoPartnerResponseElapsedTime = default(int);

				DisposeServiceRequestSubscriptions();

				this.ServiceProgressBar.Visibility = ViewStates.Gone;
			}
			else if (action == Enums.BasicServiceRequestsStatus.UserCanceled)
			{
				//Pressed Cancel - do not wait any more and cancel the request
				DisposeFirebaseSubscriptions();

				//Update the status of the service request to canceled
				if (!string.IsNullOrEmpty(this.serviceRequestModel.Key))
				{
					UpdateServiceStatus(this.serviceRequestModel.Key, this.ServiceRequest, Enums.BasicServiceRequestsStatus.UserCanceled);
				}

				this.serviceRequestNoPartnerResponseElapsedTime = default(int);

				DisposeServiceRequestSubscriptions();

				this.ServiceProgressBar.Visibility = ViewStates.Gone;
			}
			else if (action == Enums.BasicServiceRequestsStatus.Declined)
			{
				//The stuff denied the request
			}

			this.serviceRequestDialog?.Dismiss();
			this.serviceRequestDialog = null;
		}

		private void CancelCurrentServiceRequest()
		{
			if (this.serviceRequestModel?.Status != Enums.BasicServiceRequestsStatus.Received)
				return;

			//Update the status of the service request to canceled
			if (!string.IsNullOrEmpty(this.serviceRequestModel?.Key))
			{
				UpdateServiceStatus(this.serviceRequestModel.Key, this.ServiceRequest, Enums.BasicServiceRequestsStatus.UserCanceled);
			}
		}

		private async Task<bool> UpdateServiceStatusAsync(string serviceKey, string serviceName, Enums.BasicServiceRequestsStatus newStatus)
		{
			try
			{
				string url = Urls.GetBasicServiceStatusUpdateUrl(Utils.GetServiceType(serviceName), serviceKey, ((int)newStatus).ToString());

				HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

				string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
				httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

				string firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();
				httpClient.DefaultRequestHeaders.Add("FirebaseUserToken", firebaseUserToken);

				HttpResponseMessage response = await httpClient.GetAsync(url);

				return response.IsSuccessStatusCode;
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
				return false;
			}
		}

		private void UpdateServiceStatus(string serviceKey, string serviceName, Enums.BasicServiceRequestsStatus newStatus)
		{
			try
			{
				string url = Urls.GetBasicServiceStatusUpdateUrl(Utils.GetServiceType(serviceName), serviceKey, ((int)newStatus).ToString());

				Task.Run(async () =>
				{
					HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

					string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
					httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

					string firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();
					httpClient.DefaultRequestHeaders.Add("FirebaseUserToken", firebaseUserToken);

					await httpClient.GetAsync(url);
				});
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
		}

		private class FirebaseServiceRequestsPostTask : AsyncTask
		{
			private WeakReference<BasicServicesActivity> weekActivity;
			private BasicServiceRequest serviceRequestModel;
			private string newServiceRequestKey;
			private string serviceRequestType;
			private bool isRealTime;

			public FirebaseServiceRequestsPostTask(BasicServicesActivity activity, BasicServiceRequest model, string serviceType)
			{
				this.weekActivity = new WeakReference<BasicServicesActivity>(activity);
				this.serviceRequestModel = model;
				this.serviceRequestType = serviceType;
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				try
				{
					//Check if the Service mode is real time 
					Func<Task> getisRealTime = async () =>
					{
						using (HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler()))
						{
							string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
							httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

							HttpResponseMessage resultsResponse = await httpClient.GetAsync(Urls.GetIsRealTimeServiceUrl(this.serviceRequestType));
							this.isRealTime = bool.Parse(await resultsResponse.Content.ReadAsStringAsync());
						}
					};

					getisRealTime().Wait();

					this.serviceRequestModel.Status = this.isRealTime ? Enums.BasicServiceRequestsStatus.Received : Enums.BasicServiceRequestsStatus.Keep;

					DatabaseReference databaseReference = ServicesProvider.FirebaseClient.Instance.GetReference(this.serviceRequestType).Push();

					HashMap haspMapModel = BasicServiceRequestModelsFactory.ToHashMap(this.serviceRequestModel);

					databaseReference.SetValue(haspMapModel);

					this.newServiceRequestKey = databaseReference.Key;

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
				this.weekActivity.TryGetTarget(out BasicServicesActivity activity);
				activity?.HandleFirebaseServiceRequestResponse(this.isRealTime, this.newServiceRequestKey);
			}
		}

		private class FirebaseServiceRequestStatusChangeListener : Java.Lang.Object, IValueEventListener
		{
			private WeakReference<BasicServicesActivity> weakActivity;
			private string key;

			public FirebaseServiceRequestStatusChangeListener(BasicServicesActivity activity, string key)
			{
				this.weakActivity = new WeakReference<BasicServicesActivity>(activity);
				this.key = key;
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnDataChange(DataSnapshot snapshot)
			{
				this.weakActivity.TryGetTarget(out BasicServicesActivity activity);
				activity?.HandleServiceRequestStatusChange(snapshot.Value.ToString(), this.key);
			}
		}

		private class ServiceAlertDialogListener : Java.Lang.Object, IDialogInterfaceOnClickListener
		{
			private WeakReference<BasicServicesActivity> weakActivity;
			private Enums.BasicServiceRequestsStatus action;

			public ServiceAlertDialogListener(BasicServicesActivity activity, Enums.BasicServiceRequestsStatus action)
			{
				this.weakActivity = new WeakReference<BasicServicesActivity>(activity);
				this.action = action;
			}

			public void OnClick(IDialogInterface dialog, int which)
			{
				this.weakActivity.TryGetTarget(out BasicServicesActivity activity);
				activity?.HandleServiceRequestDialogSelection(this.action);
			}
		}

		private class PostBasicServiceRequestNotificationTask : AsyncTask
		{
			private string key;
			private string serviceType;

			public PostBasicServiceRequestNotificationTask(string serviceType, string key)
			{
				this.key = key;
				this.serviceType = serviceType;
			}

			protected override Object DoInBackground(params Object[] @params)
			{
				try
				{
					HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

					Func<Task> addTokensToHeader = async () =>
					{
						string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
						httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);
					};

					addTokensToHeader().Wait();

					Task<HttpResponseMessage> sendBasicServiceRequestNotificationToPartner = httpClient.GetAsync(Urls.GetSendBasicServiceRequestNotificationToPartnerUrl(this.serviceType, this.key));

					Func<Task> sendNotification = async () =>
					{
						await sendBasicServiceRequestNotificationToPartner;
					};

					sendNotification();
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