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
using Hotel.Integrated.Droid.CustomViews;
using Hotel.Integrated.Droid.Factories;
using Hotel.Integrated.Droid.Helpers;
using Hotel.Integrated.Droid.Services;
using Java.Util;
using Microsoft.AppCenter.Crashes;
using Xamarin.Essentials;
using AndroidX.Core.App;
using Hotel.Integrated.Droid.Listeners;
using Observable = System.Reactive.Linq.Observable;
using Newtonsoft.Json;
using Android.Graphics;
using Hotel.Integrated.Droid.Interfaces;
using Framework.Interfaces;
using System.Collections.Generic;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Activities
{
    public class BasicServicesActivity : AbstractActivity, IFirebaseRequestEventListener
    {
        public virtual string ServiceTitle { get; set; }
        public virtual string ServiceRequestCollectionName { get; set; }
        public virtual string ServiceType { get; set; }
        public virtual string ServiceTitleText { get; set; }
        public virtual string GetActionData() { return null; }
        public virtual void InitializeServiceControls() { }
        public TextView ServiceTitleTextView { get; set; }
        public Button ServiceSubmitButton { get; set; }
        private ClickRegulator ServiceSubmitClickRegulator { get; set; }
        public ProgressBar ServiceProgressBar { get; set; }
        private Snackbar MessageSnackBar { get; set; }
        private Subject<BasicServiceRequest> ServiceRequestSubject { get; set; }
        private BasicServiceRequest BasicServiceRequestModel { get; set; }
        private IObservable<BasicServiceRequest> BasicServiceRequestObservable { get; set; }
        private IDisposable BasicServiceRequestSubscription { get; set; }
        private CustomAlertDialog BasicServiceRequestDialog { get; set; }
        private DatabaseReference FirebaseBasicServiceRequestStatusDatabaseReference { get; set; }
        private IValueEventListener FirebaseBasicServiceRequestStatusChangeEventListener { get; set; }
        private ServiceRequestLimitsChecker ServiceRequestLimitsChecker { get; set; }

        private int basicServiceRequestNoPartnerResponseElapsedTime = default(int);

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
            BindSubscriptions();
        }

        public async Task SubmitServiceRequest()
        {
            string actionData = this.GetActionData();
            if (string.IsNullOrEmpty(actionData))
                return;

            ServiceRequestButtonStartLoading();

            if (!(await ServicesProvider.Account.ValidReservation()))
            {
                ServiceRequestButtonStopLoading();
                this.ServiceSubmitClickRegulator.Reset(nameof(ServiceSubmitButton_Click));
                UIHelper.ShowAlert(this, GetString(Resource.String.NotLoggedInText));
            }
            else if (await ServicesProvider.Account.IsCurrentDateOutsideReservationDates())
            {
                ServiceRequestButtonStopLoading();
                this.ServiceSubmitClickRegulator.Reset(nameof(ServiceSubmitButton_Click));
                UIHelper.ShowAlert(this, GetString(Resource.String.ExpiredReservation));
            }
            else
            {
                if (ServicesProvider.FirebaseClient.User == null)
                {
                    await Task.Run(async () => { await ServicesProvider.FirebaseClient.Authorize(); });

                    if (!UIHelper.IsActivityVisible(this))
                        return;

                    if (ServicesProvider.FirebaseClient.User == null)
                    {
                        ServiceRequestButtonStopLoading();
                        this.ServiceSubmitClickRegulator.Reset(nameof(ServiceSubmitButton_Click));
                        UIHelper.ShowAlert(this, GetString(Resource.String.general_error));
                    }
                    else
                    {
                        _ = Task.Run(async () =>
                        {
                            if (!await this.ServiceRequestLimitsChecker.ShouldLimitServiceRequests(this.ServiceType))
                                await RequestService(actionData);
                            else
                                this.ServiceRequestLimitsChecker.CountRequestedServices(this);
                        });
                    }
                }
                else
                {
                    _ = Task.Run(async () =>
                    {
                        if (!await this.ServiceRequestLimitsChecker.ShouldLimitServiceRequests(this.ServiceType))
                            await RequestService(actionData);
                        else
                            this.ServiceRequestLimitsChecker.CountRequestedServices(this);
                    });
                }
            }
        }

        public void HandleRequestedServices(Type type, List<IRequestModel> serviceModels)
        {
            if (!UIHelper.IsActivityVisible(this))
                return;

            if(!this.ServiceRequestLimitsChecker.IsServiceRequestLimitReached(serviceModels))
            {
                string actionData = this.GetActionData();
                _ = Task.Run(async () =>
                {
                    await RequestService(actionData);
                });
            }
            else
            {
                
                this.MessageSnackBar?.Dismiss();

                string message = $"{this.GetString(Resource.String.ServiceRequestLimitReached)}";
                this.MessageSnackBar = UIHelper.GetSnackBar(this.ParentView, message, Snackbar.LengthLong);
                this.MessageSnackBar.Show();

                this.ServiceSubmitClickRegulator.Reset(nameof(ServiceSubmitButton_Click));

                ServiceRequestButtonStopLoading();                 
            }
        }

        public async Task RequestService(string actionData)
        {
            string appCenterInstallId = HotelApplication.Instance.InstallationId;
            string reservationCode = (await SecureStorage.GetAsync("ReservationCode")).ToString();
            string roomNumber = (await SecureStorage.GetAsync("RoomNumber")).ToString();

            this.BasicServiceRequestModel = BasicServiceRequestModelsFactory.NewServiceRequest(appCenterInstallId, reservationCode, roomNumber, actionData);

            await Task.Run(async () =>
            {
                Tuple<bool, string> result = await FirebaseBasicServiceRequestPost(this.BasicServiceRequestModel, this.ServiceRequestCollectionName, this.ServiceType);
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    HandleServiceRequestResponse(result.Item1, result.Item2);
                });
            });
        }

        public void HandleServiceRequestResponse(bool isRealTime, string key)
        {
            if (!UIHelper.IsActivityVisible(this))
                return;

            if (string.IsNullOrEmpty(key))
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    ServiceRequestButtonStopLoading();
                    this.ServiceSubmitClickRegulator.Reset(nameof(ServiceSubmitButton_Click));
                    UIHelper.ShowAlert(this, this.GetString(Resource.String.general_error));
                });

                return;
            }

            this.BasicServiceRequestModel.Key = key;

            //Send Notification Partner
            Task.Run(async () =>
            {
                await PostBasicServiceRequestNotification(Utils.GetServiceType(this.ServiceRequestCollectionName), key);
            });

            if (isRealTime)
            {
                CreateServiceRequestSubscription();

                //Subscribe to Firebase to listen for updates on the Service Request
                //Any update comes push it to the local subject!
                if (FirebaseBasicServiceRequestStatusChangeEventListener != null)
                    FirebaseBasicServiceRequestStatusDatabaseReference?.RemoveEventListener(FirebaseBasicServiceRequestStatusChangeEventListener);

                this.FirebaseBasicServiceRequestStatusDatabaseReference = ServicesProvider.FirebaseClient.Instance.GetReference(this.ServiceRequestCollectionName).Child(key).Child("Status");
                this.FirebaseBasicServiceRequestStatusChangeEventListener = new FirebaseBasicServiceRequestStatusChangeListener(this, key);
                this.FirebaseBasicServiceRequestStatusDatabaseReference.AddValueEventListener(FirebaseBasicServiceRequestStatusChangeEventListener);
            }
            else
            {
                string message = $"{this.GetString(Resource.String.general_thank_you_message)} \n{Constants.HotelName} {this.GetString(Resource.String.WillBeNotifiedForYourKeepRequest)}";

                bool arePushNotificationsEnabled = NotificationManagerCompat.From(this).AreNotificationsEnabled();
                if (arePushNotificationsEnabled)
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        ServiceRequestButtonStopLoading();
                        this.ServiceSubmitClickRegulator.Reset(nameof(ServiceSubmitButton_Click));
                        UIHelper.ShowAlert(this, message);
                    });
                }
                else
                {
                    message += "\n\n" + string.Format(this.GetString(Resource.String.EnablePushNotifications), Constants.HotelName);

                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        ServiceRequestButtonStopLoading();
                        this.ServiceSubmitClickRegulator.Reset(nameof(ServiceSubmitButton_Click));
                        Android.App.AlertDialog alertDialog = UIHelper.GetAlert(this, Constants.HotelName, message);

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

            this.ServiceRequestSubject = new Subject<BasicServiceRequest>();

            Func<Exception, IObservable<BasicServiceRequest>> timeoutExceptionHandler = (ex) =>
            {
                if (ex is TimeoutException)
                {
                    this.basicServiceRequestNoPartnerResponseElapsedTime += 15;
                    int minutes = (TimeSpan.FromSeconds(this.basicServiceRequestNoPartnerResponseElapsedTime)).Minutes;

                    bool keepWaiting = minutes < 3;

                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        string minutesString = string.Empty;

                        if (minutes >= 1)
                        {
                            minutesString = minutes.ToString();
                            if (this.basicServiceRequestNoPartnerResponseElapsedTime % 60 == 30)
                            {
                                minutesString += ".5";
                            }
                            else if ((this.basicServiceRequestNoPartnerResponseElapsedTime - 15) > 0 && (this.basicServiceRequestNoPartnerResponseElapsedTime - 15) % 60 == 30)
                            {
                                minutesString += ".5";
                            }
                        }

                        if (keepWaiting)
                        {
                            string replacementMessage = !string.IsNullOrEmpty(minutesString) ? $"{minutesString} minute(s)" : $"{this.basicServiceRequestNoPartnerResponseElapsedTime} seconds";

                            string message = "\n{0} " + GetString(Resource.String.BasicServiceRequestCancelOption);

                            if (this.BasicServiceRequestDialog == null)
                            {
                                this.BasicServiceRequestDialog = new CustomAlertDialog(this, string.Format(message, "15 seconds"), cancelAnimation: false);
                                this.BasicServiceRequestDialog.SetButton((int)DialogButtonType.Negative, GetString(Resource.String.Keep), new BasicServiceRequestAlertDialogListener(this, Enums.BasicServiceRequestsStatus.Keep));
                                this.BasicServiceRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.Discard), new BasicServiceRequestAlertDialogListener(this, Enums.BasicServiceRequestsStatus.UserCanceled));
                                this.BasicServiceRequestDialog.SetCancelable(false);
                                this.BasicServiceRequestDialog.Show();
                            }
                            else
                            {
                                if (this.BasicServiceRequestDialog.IsShowing)
                                {
                                    this.BasicServiceRequestDialog.SetMessageAndAnimation(string.Format(message, replacementMessage), cancelAnimation: false);
                                }
                                else
                                {
                                    this.BasicServiceRequestDialog.SetMessageAndAnimation(string.Format(message, "15 seconds"), cancelAnimation: false);
                                    this.BasicServiceRequestDialog.Show();
                                }
                            }
                        }
                        //After 3 minutes do not let the user wait any more - promt cancel dialog
                        else
                        {
                            if (this.BasicServiceRequestDialog == null)
                            {
                                this.BasicServiceRequestDialog = new CustomAlertDialog(this, string.Empty, cancelAnimation: true);
                                this.BasicServiceRequestDialog.SetButton((int)DialogButtonType.Negative, GetString(Resource.String.Keep), new BasicServiceRequestAlertDialogListener(this, Enums.BasicServiceRequestsStatus.Keep));
                                this.BasicServiceRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.Discard), new BasicServiceRequestAlertDialogListener(this, Enums.BasicServiceRequestsStatus.UserCanceled));
                                this.BasicServiceRequestDialog.SetCancelable(false);
                            }

                            this.BasicServiceRequestDialog.SetMessageAndResetAnimation(GetString(Resource.String.BasicServiceStuffNotAvailable));

                            this.BasicServiceRequestDialog.Show();
                        }
                    });

                    if (keepWaiting)
                    {
                        return this.BasicServiceRequestObservable;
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

            this.BasicServiceRequestObservable = this.ServiceRequestSubject.AsObservable()
                .Timeout(TimeSpan.FromSeconds(15))
                .Catch(timeoutExceptionHandler);

            this.BasicServiceRequestSubscription = this.BasicServiceRequestObservable.
                ObserveOn(SynchronizationContext.Current)
                .Subscribe(onNext: (response) =>
                {
                    //Hide any timeout pop ups 
                    if (this.BasicServiceRequestDialog == null)
                    {
                        this.BasicServiceRequestDialog = new CustomAlertDialog(this, string.Empty, cancelAnimation: true);
                    }

                    if (response.Status == Enums.BasicServiceRequestsStatus.Accepted)
                    {
                        DisposeFirebaseSubscriptions();
                        DisposeServiceRequestSubscriptions();

                        this.BasicServiceRequestDialog.SetMessageAndAnimation("Hotel stuff accepted your request!", cancelAnimation: true);
                        Button negativeButton = this.BasicServiceRequestDialog.GetButton((int)DialogButtonType.Negative);
                        if (negativeButton != null)
                            negativeButton.Visibility = ViewStates.Gone;

                        Button positiveButton = this.BasicServiceRequestDialog.GetButton((int)DialogButtonType.Positive);
                        this.BasicServiceRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), new BasicServiceRequestAlertDialogListener(this, Enums.BasicServiceRequestsStatus.Accepted));
                        if (positiveButton != null)
                            positiveButton.Text = GetString(Resource.String.OK);

                        this.BasicServiceRequestDialog.Show();
                    }
                    else if (response.Status == Enums.BasicServiceRequestsStatus.Received)
                    {

                    }
                    else if (response.Status == Enums.BasicServiceRequestsStatus.Declined)
                    {
                        DisposeFirebaseSubscriptions();
                        DisposeServiceRequestSubscriptions();

                        this.BasicServiceRequestDialog.SetMessageAndAnimation("Hotel stuff declined your request", cancelAnimation: true);

                        Button negativeButton = this.BasicServiceRequestDialog.GetButton((int)DialogButtonType.Negative);
                        if (negativeButton != null)
                            negativeButton.Visibility = ViewStates.Gone;

                        Button positiveButton = this.BasicServiceRequestDialog.GetButton((int)DialogButtonType.Positive);
                        this.BasicServiceRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), new BasicServiceRequestAlertDialogListener(this, Enums.BasicServiceRequestsStatus.Declined));
                        if (positiveButton != null)
                            positiveButton.Text = GetString(Resource.String.OK);

                        this.BasicServiceRequestDialog.Show();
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

        private void BindSubscriptions()
        {
            this.ServiceSubmitClickRegulator = new ClickRegulator();
            this.ServiceRequestLimitsChecker = new ServiceRequestLimitsChecker();
            this.ServiceSubmitButton.Click += ServiceSubmitButton_Click;
        }

        private async void ServiceSubmitButton_Click(object sender, EventArgs e)
        {
            if (this.ServiceSubmitClickRegulator.GetAndSet(nameof(ServiceSubmitButton_Click)))
                return;

            await SubmitServiceRequest();
        }

        private void DisposeSubscriptions()
        {
            this.ServiceSubmitClickRegulator?.Dispose();
            this.ServiceSubmitClickRegulator = null;

            this.ServiceSubmitButton.Click -= ServiceSubmitButton_Click;

            this.BasicServiceRequestDialog?.Dismiss();

            this.ServiceRequestLimitsChecker?.Dispose();
            this.ServiceRequestLimitsChecker = null;

            DisposeServiceRequestSubscriptions();
            DisposeFirebaseSubscriptions();
        }

        private void DisposeServiceRequestSubscriptions()
        {
            this.ServiceRequestSubject?.Dispose();
            this.ServiceRequestSubject = null;

            this.BasicServiceRequestObservable = null;

            this.BasicServiceRequestSubscription?.Dispose();
            this.BasicServiceRequestSubscription = null;
        }

        public void DisposeFirebaseSubscriptions()
        {
            if (FirebaseBasicServiceRequestStatusChangeEventListener != null)
                FirebaseBasicServiceRequestStatusDatabaseReference?.RemoveEventListener(FirebaseBasicServiceRequestStatusChangeEventListener);

            FirebaseBasicServiceRequestStatusChangeEventListener = null;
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

        public void HandleServiceRequestStatusChange(string status, string key)
        {
            BasicServiceRequest serviceModel = BasicServiceRequestModelsFactory.FromStatusAndKey(status, key);

            this.BasicServiceRequestModel.Status = serviceModel.Status;

            if (this.BasicServiceRequestModel.Status == Enums.BasicServiceRequestsStatus.Received || this.BasicServiceRequestModel.Status == Enums.BasicServiceRequestsStatus.SystemCanceled)
            {

            }
            else
            {
                this.ServiceProgressBar.Visibility = ViewStates.Gone;
                this.ServiceRequestSubject?.OnNext(BasicServiceRequestModel);
            }
        }

        public void HandleServiceRequestDialogSelection(Enums.BasicServiceRequestsStatus action)
        {
            //Pressed Ok! when the stuff accepted the request
            if (action == Enums.BasicServiceRequestsStatus.Accepted)
            {
                this.ResetControls();
                this.Finish();
            }
            else if (action == Enums.BasicServiceRequestsStatus.Keep)
            {
                //Pressed Cancel - do not wait any more and set the Status of the request to Keep
                DisposeFirebaseSubscriptions();

                //Update the status of the service request to Keep
                Task.Run(async () =>
                    {
                        bool success = await UpdateServiceStatusAsync(this.BasicServiceRequestModel?.Key, this.ServiceRequestCollectionName, Enums.BasicServiceRequestsStatus.Keep);
                        if (success)
                        {
                            if (this.BasicServiceRequestModel != null)
                                this.BasicServiceRequestModel.Status = Enums.BasicServiceRequestsStatus.Keep;

                            MainThread.BeginInvokeOnMainThread(() =>
                            {
                                if (!UIHelper.IsActivityVisible(this))
                                    return;

                                ServiceRequestButtonStopLoading();

                                //Show Snack Bar
                                string message = $"{Constants.HotelName} {this.GetString(Resource.String.WillBeNotifiedForYourKeepRequest)}";
                                this.MessageSnackBar = UIHelper.GetSnackBar(this.ParentView, message, Snackbar.LengthIndefinite);
                                this.MessageSnackBar.SetAction(GetString(Resource.String.OK), new MessageDialogListener(this));
                                this.MessageSnackBar.SetActionTextColor(Color.White);
                                this.MessageSnackBar.Show();

                            });
                        }
                        else
                        {
                            MainThread.BeginInvokeOnMainThread(() =>
                            {
                                if (!UIHelper.IsActivityVisible(this))
                                    return;

                                this.ServiceSubmitClickRegulator.Reset(nameof(ServiceSubmitButton_Click));

                                ServiceRequestButtonStopLoading();
                            });
                        }
                    });

                this.basicServiceRequestNoPartnerResponseElapsedTime = default(int);
                DisposeServiceRequestSubscriptions();
            }
            else if (action == Enums.BasicServiceRequestsStatus.UserCanceled)
            {
                //Pressed Cancel - do not wait any more and cancel the request
                DisposeFirebaseSubscriptions();

                //Update the status of the service request to canceled				
                UpdateServiceStatus(this.BasicServiceRequestModel?.Key, this.ServiceRequestCollectionName, Enums.BasicServiceRequestsStatus.UserCanceled);

                this.basicServiceRequestNoPartnerResponseElapsedTime = default(int);

                DisposeServiceRequestSubscriptions();

                this.ServiceProgressBar.Visibility = ViewStates.Gone;

                this.ServiceSubmitClickRegulator.Reset(nameof(ServiceSubmitButton_Click));
            }
            else if (action == Enums.BasicServiceRequestsStatus.Declined)
            {
                //The stuff denied the request
                this.ServiceSubmitClickRegulator.Reset(nameof(ServiceSubmitButton_Click));
                this.ServiceProgressBar.Visibility = ViewStates.Gone;
            }

            this.BasicServiceRequestDialog?.Dismiss();
            this.BasicServiceRequestDialog = null;
        }

        private void CancelCurrentServiceRequest()
        {
            if (string.IsNullOrEmpty(this.BasicServiceRequestModel?.Key))
                return;

            string hotelConfigurationJsonString = ServicesProvider.Cache.Get(Enums.CacheItem.HotelConfiguration.ToString());
            if (string.IsNullOrEmpty(hotelConfigurationJsonString))
                return;

            HotelConfiguration hotelConfiguration = JsonConvert.DeserializeObject<HotelConfiguration>(hotelConfigurationJsonString);

            hotelConfiguration.ServicesConfiguration.TryGetValue(this.ServiceType, out bool isRelaTimeValue);
            bool isRealTime = isRelaTimeValue;

            //Non Real Time Requests are not canceled
            if (!isRealTime)
                return;
            Enums.BasicServiceRequestsStatus cancellableStatus = Enums.BasicServiceRequestsStatus.Received;

            //Update the status of the service request to canceled
            if (this.BasicServiceRequestModel.Status == cancellableStatus)
            {
                UpdateServiceStatus(this.BasicServiceRequestModel.Key, this.ServiceRequestCollectionName, Enums.BasicServiceRequestsStatus.UserCanceled);
            }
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

                    string url = Urls.GetBasicServiceStatusUpdateUrl(Utils.GetServiceType(serviceName), serviceKey, ((int)newStatus).ToString());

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

        private void UpdateServiceStatus(string serviceKey, string serviceName, Enums.BasicServiceRequestsStatus newStatus)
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

                        string url = Urls.GetBasicServiceStatusUpdateUrl(Utils.GetServiceType(serviceName), serviceKey, ((int)newStatus).ToString());

                        await httpClient.GetAsync(url);
                    }
                });
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        public void HandleMessageDialogSelection()
        {
            this.MessageSnackBar?.Dismiss();
            this.MessageSnackBar = null;

            this.Finish();
        }

        private async Task<Tuple<bool, string>> FirebaseBasicServiceRequestPost(BasicServiceRequest serviceRequestModel, string serviceRequestCollectionName, string serviceRequestType)
        {
            string newServiceRequestKey = null;
            bool isRealTime = false;

            HotelHttpClient httpClient = null;
            try
            {
                //Check the Cache first for the Hotelconfiguration object - if not exists make the web request and store it
                string hotelConfigurationJsonString = ServicesProvider.Cache.Get(Enums.CacheItem.HotelConfiguration.ToString());
                if (string.IsNullOrEmpty(hotelConfigurationJsonString))
                {
                    httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

                    string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
                    httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

                    HttpResponseMessage isRealTimeResultResponse = await httpClient.GetAsync(Urls.GetHotelConfiguration());
                    if (isRealTimeResultResponse.IsSuccessStatusCode)
                    {
                        hotelConfigurationJsonString = await isRealTimeResultResponse.Content.ReadAsStringAsync();
                        ServicesProvider.Cache.Set(Enums.CacheItem.HotelConfiguration.ToString(), hotelConfigurationJsonString, TimeSpan.FromDays(360));
                    }
                }

                if (!string.IsNullOrEmpty(hotelConfigurationJsonString))
                {
                    HotelConfiguration servicesConfiguration = JsonConvert.DeserializeObject<HotelConfiguration>(hotelConfigurationJsonString);
                    servicesConfiguration.ServicesConfiguration.TryGetValue(serviceRequestType, out bool isRelaTimeValue);
                    isRealTime = isRelaTimeValue;
                }

                serviceRequestModel.Status = isRealTime ? Enums.BasicServiceRequestsStatus.Received : Enums.BasicServiceRequestsStatus.Keep;

                DatabaseReference databaseReference = ServicesProvider.FirebaseClient.Instance.GetReference(serviceRequestCollectionName).Push();

                HashMap haspMapModel = BasicServiceRequestModelsFactory.ToHashMap(serviceRequestModel);

                databaseReference.SetValue(haspMapModel);

                newServiceRequestKey = databaseReference.Key;
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
            finally
            {
                httpClient?.Dispose();
            }

            return new Tuple<bool, string>(isRealTime, newServiceRequestKey);
        }

        private class FirebaseBasicServiceRequestStatusChangeListener : Java.Lang.Object, IValueEventListener
        {
            private WeakReference<BasicServicesActivity> weakActivity;
            private string key;

            public FirebaseBasicServiceRequestStatusChangeListener(BasicServicesActivity activity, string key)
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

        private class BasicServiceRequestAlertDialogListener : Java.Lang.Object, IDialogInterfaceOnClickListener
        {
            private WeakReference<BasicServicesActivity> weakActivity;
            private Enums.BasicServiceRequestsStatus action;

            public BasicServiceRequestAlertDialogListener(BasicServicesActivity activity, Enums.BasicServiceRequestsStatus action)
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

        private async Task PostBasicServiceRequestNotification(string serviceType, string key)
        {
            HotelHttpClient httpClient = null;
            try
            {
                httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

                string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
                httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

                await httpClient.GetAsync(Urls.GetSendBasicServiceRequestNotificationToPartnerUrl(serviceType, key));
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
            finally
            {
                httpClient?.Dispose();
            }
        }

        private class MessageDialogListener : Java.Lang.Object, View.IOnClickListener
        {
            private WeakReference<BasicServicesActivity> weakActivity;

            public MessageDialogListener(BasicServicesActivity activity)
            {
                this.weakActivity = new WeakReference<BasicServicesActivity>(activity);
            }

            public void OnClick(View v)
            {
                this.weakActivity.TryGetTarget(out BasicServicesActivity activity);
                activity?.HandleMessageDialogSelection();
            }
        }
    }
}