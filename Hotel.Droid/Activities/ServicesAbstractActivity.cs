using System;
using System.Collections.Generic;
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
using Hotel.Droid.CustomViews;
using Hotel.Droid.Factories;
using Hotel.Droid.Helpers;
using Microsoft.AppCenter.Crashes;
using Xamarin.Essentials;

namespace Hotel.Droid.Activities
{
	public class ServicesAbstractActivity : AbstractActivity
	{
		public virtual string ServiceTitle { get; set; }
		public virtual string ServiceRequest { get; set; }
		public virtual string ServiceTitleText { get; set; }

		private IDisposable ServiceRequestClickObservable { get; set; }
		private BasicServiceRequest ServiceRequestModel { get; set; }

		public TextView ServiceTitleTextView { get; set; }
		public Button ServiceSubmitButton { get; set; }
		public ProgressBar ServiceProgressBar { get; set; }

		public virtual string GetActionData() { return null; }
		public virtual void InitializeServiceControls() { }

		public Subject<BasicServiceRequest> ServiceRequestSubject { get; set; }
		private IObservable<BasicServiceRequest> ServiceRequestObservable { get; set; }
		private IDisposable ServiceRequestSubscription { get; set; }

		private int ServiceRequestNoPartnerResponseEllapsedTime = default(int);
		private CustomAlertDialog ServiceRequestDialog;

		private FirebaseServiceRequestsPostTask firebaseServiceRequestTask;

		private DatabaseReference FirebaseStatusDatabaseReference;
		private IValueEventListener FirebaseStatusChangeEventListener;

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

			this.ServiceRequestClickObservable = ServiceRequestClickObservable ?? Observable.FromEventPattern(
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

			if (!(await Account.ValidReservation()))
			{
				MainThread.BeginInvokeOnMainThread(() =>
				{
					ServiceRequestButtonStopLoading();
					UIHelper.ShowAlert(this, "Please verify your reservation first");
				});
			}
			else if (await Account.HasReservationExpired())
			{
				MainThread.BeginInvokeOnMainThread(() =>
				{
					ServiceRequestButtonStopLoading();
					UIHelper.ShowAlert(this, "Services are provided between check in and check out dates.");
				});
			}
			else
			{
				if (ServicesProvider.FirebaseClient.User == null)
				{
					await ServicesProvider.FirebaseClient.Authorize();

					//TODO: Verify if we are still in this Activity!(add the rest Activities cases)
					var currentActivity = (this.Application as HotelApplication)?.GetCurrentActivity();

					var serviceRequest = this.ServiceRequest;
					Type serviceActivityType = null;
					if (serviceRequest == $"{Enums.RoomServices.DoNotDisturb}Requests")
					{
						serviceActivityType = typeof(DoNotDisturbActivity);
					}
					if (serviceRequest == $"{Enums.RoomServices.Amenities}Requests")
					{
						serviceActivityType = typeof(AmenitiesActivity);
					}
					if (serviceRequest == $"{Enums.HotelServices.EarlyCheckIn}Requests")
					{
						serviceActivityType = typeof(EarlyCheckInLateCheckOutActivity);
					}
					if (serviceRequest == $"{Enums.HotelServices.LateCheckOut}Requests")
					{
						serviceActivityType = typeof(EarlyCheckInLateCheckOutActivity);
					}
					if (serviceRequest == $"{Enums.HotelServices.Baggage}Requests")
					{
						serviceActivityType = typeof(BaggageRequestActivity);
					}

					if (currentActivity == null || !(currentActivity.GetType() == serviceActivityType))
						return;

					if (ServicesProvider.FirebaseClient.User == null)
					{
						MainThread.BeginInvokeOnMainThread(() =>
						{
							ServiceRequestButtonStopLoading();
							UIHelper.ShowAlert(this, "GeneralErrorMessage");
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
			var appCenterInstallId = (this.Application as HotelApplication)?.InstallationId;

			var reservationCode = (await SecureStorage.GetAsync("ReservationCode")).ToString();
			var roomNumber = (await SecureStorage.GetAsync("RoomNumber")).ToString();
			var email = (await SecureStorage.GetAsync("Email")).ToString();
			var userIdentifier = Utils.GetUserIdentifier(roomNumber, email);

			var actionData = this.GetActionData();
			
			this.ServiceRequestModel = BasicServiceRequestModelsFactory.NewServiceRequest(appCenterInstallId, reservationCode,int.Parse(roomNumber), userIdentifier, actionData);

			this.firebaseServiceRequestTask = new FirebaseServiceRequestsPostTask(this, this.ServiceRequestModel, this.ServiceRequest);
			this.firebaseServiceRequestTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		public void HandleFirebaseServiceRequestResponse(string key)
		{
			//Send Notification to Service Request Partner
			//var notificationTask = new PostMealRequestNotificationTask(key);
			//notificationTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);

			CreateServiceRequestSubscription(key);

			//Subscribe to Firebase to listen for updates on the Service Request
			//Any update comes push it to the local subject!
			if (FirebaseStatusChangeEventListener != null)
			{
				FirebaseStatusDatabaseReference?.RemoveEventListener(FirebaseStatusChangeEventListener);
			}

			FirebaseStatusDatabaseReference = ServicesProvider.FirebaseClient.Instance.GetReference(this.ServiceRequest).Child(key).Child("Status");

			FirebaseStatusChangeEventListener = new FirebaseServiceRequestStatusChangeListener(this, key);

			FirebaseStatusDatabaseReference.AddValueEventListener(FirebaseStatusChangeEventListener);
		}

		private void CreateServiceRequestSubscription(string key)
		{
			DisposeServiceRequestSubscriptions();

			this.ServiceRequestSubject = new Subject<BasicServiceRequest>();
			this.ServiceRequestModel.Key = key;

			Func<Exception, IObservable<BasicServiceRequest>> myExceptionHandler = (ex) =>
			{
				if (ex is TimeoutException)
				{
					this.ServiceRequestNoPartnerResponseEllapsedTime += 15;
					var minutes = (TimeSpan.FromSeconds(this.ServiceRequestNoPartnerResponseEllapsedTime)).Minutes;

					var keepwaiting = minutes < 3;

					MainThread.BeginInvokeOnMainThread(() =>
					{
						var minutesString = string.Empty;

						if (minutes >= 1)
						{
							minutesString = minutes.ToString();
							if (this.ServiceRequestNoPartnerResponseEllapsedTime % 60 == 30)
							{
								minutesString += ".5";
							}
							else if ((this.ServiceRequestNoPartnerResponseEllapsedTime - 15) > 0 && (this.ServiceRequestNoPartnerResponseEllapsedTime - 15) % 60 == 30)
							{
								minutesString += ".5";
							}
						}

						if (keepwaiting)
						{
							var replacementmessage = !string.IsNullOrEmpty(minutesString) ? $"{minutesString} minute(s)" : $"{this.ServiceRequestNoPartnerResponseEllapsedTime} seconds";

							var message = "{0} passed and the hotel staff is not responding. You can wait a little longer or cancel you request.";

							if (this.ServiceRequestDialog == null)
							{
								this.ServiceRequestDialog = new CustomAlertDialog(this, String.Format(message, "15 seconds"), cancelAnimation: false);
								this.ServiceRequestDialog.SetButton((int)DialogButtonType.Positive, "Cancel", new ServiceAlertDialogListener(this, Enums.BasicServiceRequestsStatus.UserCanceled));
								this.ServiceRequestDialog.SetCancelable(false);
								this.ServiceRequestDialog.Show();
							}
							else
							{
								if (this.ServiceRequestDialog.IsShowing)
								{
									this.ServiceRequestDialog.SetMessageAndAnimation(String.Format(message, replacementmessage), cancelAnimation: false);
								}
								else
								{
									this.ServiceRequestDialog.SetMessageAndAnimation(String.Format(message, "15 seconds"), cancelAnimation: false);
									this.ServiceRequestDialog.Show();
								}
							}
						}
						//After 3 minutes do not let the user wait any more - promt cancel dialog
						else
						{
							if (this.ServiceRequestDialog == null)
							{
								this.ServiceRequestDialog = new CustomAlertDialog(this, string.Empty, cancelAnimation: true);
							}

							this.ServiceRequestDialog.SetMessageAndResetAnimation("Seems that the hotel staff is not available at this time.Please try again later.");

							var positiveButton = this.ServiceRequestDialog.GetButton((int)DialogButtonType.Positive);
							this.ServiceRequestDialog.SetButton((int)DialogButtonType.Positive, "OK", new ServiceAlertDialogListener(this, Enums.BasicServiceRequestsStatus.UserCanceled));
							if (positiveButton != null)
							{
								positiveButton.Text = "OK";
							}

							this.ServiceRequestDialog.SetCancelable(false);
							this.ServiceRequestDialog.Show();
						}
					});

					if (keepwaiting)
					{
						return this.ServiceRequestObservable;
					}
					else
					{
						DisposeFirebaseSubscriptions();
						DisposeServiceRequestSubscriptions();

						return System.Reactive.Linq.Observable.Empty<BasicServiceRequest>();
					}
				}
				else
				{
					DisposeFirebaseSubscriptions();
					DisposeServiceRequestSubscriptions();

					return System.Reactive.Linq.Observable.Empty<BasicServiceRequest>();
				}
			};

			this.ServiceRequestObservable = this.ServiceRequestSubject.AsObservable()
				.Timeout(TimeSpan.FromSeconds(15))
				.Catch(myExceptionHandler);

			this.ServiceRequestSubscription = this.ServiceRequestObservable.
				ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (response) =>
				{
					//Hide any timeout pop ups 
					if (this.ServiceRequestDialog == null)
					{
						this.ServiceRequestDialog = new CustomAlertDialog(this, string.Empty, cancelAnimation: true);
					}

					if (response.Status == Enums.BasicServiceRequestsStatus.Accepted)
					{
						DisposeFirebaseSubscriptions();
						DisposeServiceRequestSubscriptions();

						this.ServiceRequestDialog.SetMessageAndAnimation("Hotel stuff Accepted your request! \n Press OK!", cancelAnimation: true);
						var positiveButton = this.ServiceRequestDialog.GetButton((int)DialogButtonType.Positive);
						this.ServiceRequestDialog.SetButton((int)DialogButtonType.Positive, "OK!", new ServiceAlertDialogListener(this, Enums.BasicServiceRequestsStatus.Accepted));
						if (positiveButton != null)
						{
							positiveButton.Text = "OK!";
						}
						this.ServiceRequestDialog.Show();
					}
					else if (response.Status == Enums.BasicServiceRequestsStatus.Received)
					{

					}
					else if (response.Status == Enums.BasicServiceRequestsStatus.Declined)
					{
						DisposeFirebaseSubscriptions();
						DisposeServiceRequestSubscriptions();

						this.ServiceRequestDialog.SetMessageAndAnimation("Hotel stuff Declined your request", cancelAnimation: true);
						this.ServiceRequestDialog.SetButton((int)DialogButtonType.Positive, "OK", new ServiceAlertDialogListener(this, Enums.BasicServiceRequestsStatus.Declined));
						var positiveButton = this.ServiceRequestDialog.GetButton((int)DialogButtonType.Positive);
						if (positiveButton != null)
						{
							positiveButton.Text = "OK";
						}
						this.ServiceRequestDialog.Show();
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
			this.ServiceRequestClickObservable?.Dispose();
			this.ServiceRequestClickObservable = null;

			this.firebaseServiceRequestTask?.Cancel(true);
			this.firebaseServiceRequestTask = null;

			DisposeServiceRequestSubscriptions();
			DisposeFirebaseSubscriptions();
		}

		private void DisposeServiceRequestSubscriptions()
		{
			this.firebaseServiceRequestTask?.Cancel(true);
			this.firebaseServiceRequestTask = null;

			this.ServiceRequestSubject?.Dispose();
			this.ServiceRequestSubject = null;

			this.ServiceRequestObservable = null;

			this.ServiceRequestSubscription?.Dispose();
			this.ServiceRequestSubscription = null;
		}

		public void DisposeFirebaseSubscriptions()
		{
			if (FirebaseStatusChangeEventListener != null)
			{
				FirebaseStatusDatabaseReference?.RemoveEventListener(FirebaseStatusChangeEventListener);
			}
			FirebaseStatusChangeEventListener = null;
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
			var serviceRequestModel = BasicServiceRequestModelsFactory.FromStatusAndKey(status, key);

			this.ServiceRequestModel.Status = serviceRequestModel.Status;

			if (serviceRequestModel.Status == Enums.BasicServiceRequestsStatus.Received)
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
			else if (action == Enums.BasicServiceRequestsStatus.UserCanceled)
			{
				//Pressed Cancel - do not wait any more and cancel the request
				DisposeFirebaseSubscriptions();

				//Update the status of the service request to canceled
				if (!string.IsNullOrEmpty(this.ServiceRequestModel.Key))
				{
					var cancelRequestTransferTask = new FirebaseServiceRequestUpdateStatusTask(this.ServiceRequestModel.Key, (this.Application as HotelApplication)?.InstallationId, this.ServiceRequest, Enums.BasicServiceRequestsStatus.UserCanceled);
					cancelRequestTransferTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
				}

				this.ServiceRequestNoPartnerResponseEllapsedTime = default(int);

				DisposeServiceRequestSubscriptions();

				this.ServiceProgressBar.Visibility = ViewStates.Gone;
			}
			else if (action == Enums.BasicServiceRequestsStatus.Declined)
			{
				//The stuff denied the request
			}

			this.ServiceRequestDialog?.Dismiss();
			this.ServiceRequestDialog = null;
		}

		private void CancelCurrentServiceRequest()
		{
			if (this.ServiceRequestModel?.Status != Enums.BasicServiceRequestsStatus.Received)
				return;

			//Update the status of the service request to canceled
			if (!string.IsNullOrEmpty(this.ServiceRequestModel?.Key))
			{
				var cancelRequestTransferTask = new FirebaseServiceRequestUpdateStatusTask(this.ServiceRequestModel.Key, (this.Application as HotelApplication)?.InstallationId, this.ServiceRequest, Enums.BasicServiceRequestsStatus.UserCanceled);
				cancelRequestTransferTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
			}
		}

		private class FirebaseServiceRequestsPostTask : AsyncTask
		{
			private WeakReference<ServicesAbstractActivity> weekActivity;
			private BasicServiceRequest serviceRequestModel;
			private string newServiceRequestKey;
			private string ServiceRequestType;

			public FirebaseServiceRequestsPostTask(ServicesAbstractActivity activity, BasicServiceRequest model, string serviceRequestType)
			{
				this.weekActivity = new WeakReference<ServicesAbstractActivity>(activity);
				this.serviceRequestModel = model;
				this.ServiceRequestType = serviceRequestType;
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				try
				{
					DatabaseReference databaseReference = ServicesProvider.FirebaseClient.Instance.GetReference(this.ServiceRequestType).Push();

					var haspmapModel = BasicServiceRequestModelsFactory.ToHashMap(this.serviceRequestModel);

					databaseReference.SetValue(haspmapModel);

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
				this.weekActivity.TryGetTarget(out var activity);
				activity?.HandleFirebaseServiceRequestResponse(this.newServiceRequestKey);
			}
		}

		private class FirebaseServiceRequestStatusChangeListener : Java.Lang.Object, IValueEventListener
		{
			private WeakReference<ServicesAbstractActivity> weakActivity;
			private string key;

			public FirebaseServiceRequestStatusChangeListener(ServicesAbstractActivity activity, string key)
			{
				this.weakActivity = new WeakReference<ServicesAbstractActivity>(activity);
				this.key = key;
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnDataChange(DataSnapshot snapshot)
			{
				this.weakActivity.TryGetTarget(out var activity);
				activity?.HandleServiceRequestStatusChange(snapshot.Value.ToString(), this.key);
			}
		}

		private class FirebaseServiceRequestUpdateStatusTask : AsyncTask
		{
			private Enums.BasicServiceRequestsStatus status;
			private string key;
			private string installationId;
			private string serviceType;

			public FirebaseServiceRequestUpdateStatusTask(string key, string installId, string service, Enums.BasicServiceRequestsStatus newstatus)
			{
				this.status = newstatus;
				this.installationId = installId;
				this.key = key;
				this.serviceType = service;
			}
			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				try
				{
					DatabaseReference itemRef = ServicesProvider.FirebaseClient.Instance.GetReference(this.serviceType).Child(this.key);
					var updateData = new Dictionary<string, Java.Lang.Object>();
					updateData.Add("Status", (int)this.status);
					updateData.Add("InstallationId_Status", string.Format("{0}_{1}", this.installationId, (int)this.status));
					itemRef.UpdateChildren(updateData);
				}
				catch (Exception)
				{

				}

				return null;
			}
		}

		private class ServiceAlertDialogListener : Java.Lang.Object, IDialogInterfaceOnClickListener
		{
			private WeakReference<ServicesAbstractActivity> weakActivity;
			private Enums.BasicServiceRequestsStatus action;

			public ServiceAlertDialogListener(ServicesAbstractActivity activity, Enums.BasicServiceRequestsStatus action)
			{
				this.weakActivity = new WeakReference<ServicesAbstractActivity>(activity);
				this.action = action;
			}

			public void OnClick(IDialogInterface dialog, int which)
			{
				this.weakActivity.TryGetTarget(out var activity);
				activity?.HandleServiceRequestDialogSelection(this.action);
			}
		}
	}
}