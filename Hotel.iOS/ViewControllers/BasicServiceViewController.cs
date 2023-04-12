using System;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Threading;
using System.Threading.Tasks;
using Firebase.Database;
using Hotel.iOS.Helpers;
using Microsoft.AppCenter.Crashes;
using UIKit;
using Xamarin.Essentials;
using Hotel.iOS.Interfaces;
using Framework.Common;
using Framework.Models;
using Hotel.iOS.Factories;
using Framework.Helpers;
using System.Collections.Generic;
//using TTGSnackBar;
using Foundation;
using Microsoft.AppCenter.Analytics;
using static Hotel.iOS.Helpers.NativeDisposer;
using Hotel.iOS.Services;
using Newtonsoft.Json;
using System.Net;
using Framework.Interfaces;

namespace Hotel.iOS.ViewControllers
{
    public abstract class BasicServiceViewController : AbstractViewController, ISpecialDisposable, IFirebaseRequestEventListener
    {
        public virtual string ServiceTitle { get; set; }
        public virtual string ServiceRequestCollectionName { get; set; }
        public virtual string ServiceTitleUILabelText { get; set; }
        public virtual string ServiceType { get; set; }

        private BasicServiceRequest BasicServiceRequest { get; set; }
        public virtual UILabel ServiceTitleUILabel { get; set; }
        public virtual UIButton ServiceSubmitUIButton { get; set; }

        public virtual UIActivityIndicatorView ServiceActivityIndicator { get; set; }
        public virtual string GetActionData() { return null; }
        public virtual void InitializeServiceControlls() { }
        public virtual void ResetServiceViewController() { }
        private ClickRegulator SubmitButtonClickRequlator { get; set; }
        private ServiceRequestLimitsChecker ServiceRequestLimitsChecker { get; set; }

        private DatabaseReference FirebaseStatusDatabaseReference { get; set; }

        public Subject<BasicServiceRequest> ServiceRequestSubject { get; set; }

        private int ServiceRequestNoPartnerResponseEllapsedTime = default(int);
        private CustomAlertViewController ServiceRequestDialog { get; set; }

        private IObservable<BasicServiceRequest> ServiceRequestObservable { get; set; }
        private IDisposable ServiceRequestSubscription { get; set; }

        private bool Completed;

        public BasicServiceViewController(IntPtr handle) : base(handle)
        {

        }

        public override void ViewDidLoad()
        {
            base.ViewDidLoad();
            this.Initialize();
        }

        public void Initialize()
        {
            InitializeServiceControlls();

            this.ServiceActivityIndicator.Hidden = true;
            this.Title = this.ServiceTitle;
            if (this.ServiceTitleUILabel != null)
            {
                this.ServiceTitleUILabel.Text = this.ServiceTitleUILabelText;
            }
        }

        public override void ViewWillAppear(bool animated)
        {
            base.ViewWillAppear(animated);
            this.NavigationController.NavigationBar.Hidden = false;
            BindSubscriptions();
            InitFlow();
        }

        public override void ViewWillDisappear(bool animated)
        {
            CancelCurrentServiceRequest();
            DisposeSubscriptions();

            if (this.IsMovingFromParentViewController)
                this.View.DisposeEx();

            base.ViewWillDisappear(animated);
        }

        public override void BindSubscriptions()
        {
            this.SubmitButtonClickRequlator = new ClickRegulator();
            this.ServiceRequestLimitsChecker = new ServiceRequestLimitsChecker();
            this.ServiceSubmitUIButton.TouchUpInside += ServiceSubmitUIButton_TouchUpInside;
            base.BindSubscriptions();
        }

        private void InitFlow()
        {
            if (this.Completed)
            {
                (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);
                this.Completed = false;
                return;
            }
        }

        private async void ServiceSubmitUIButton_TouchUpInside(object sender, EventArgs e)
        {
            await SubmitServiceRequest();
        }

        public async Task SubmitServiceRequest()
        {
            string actionData = this.GetActionData();
            if (string.IsNullOrEmpty(actionData))
                return;

            if (this.SubmitButtonClickRequlator.GetAndSet(nameof(ServiceSubmitUIButton_TouchUpInside)))
                return;

            ServiceRequestButtonStartLoading();

            if (!await ServicesProvider.Account.ValidCheckedInReservation())
            {
                this.SubmitButtonClickRequlator?.Reset(nameof(ServiceSubmitUIButton_TouchUpInside));
                ServiceRequestButtonStopLoading();
                ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.PleaseVerifyYourReservationFirst);
            }
            else if (await ServicesProvider.Account.IsCurrentDateOutsizeReservationDates())
            {
                this.SubmitButtonClickRequlator?.Reset(nameof(ServiceSubmitUIButton_TouchUpInside));
                ServiceRequestButtonStopLoading();
                ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.ExpiredReservation);
            }
            else
            {
                if (ServicesProvider.FirebaseClient.User == null)
                {
                    await Task.Run(async () => { await ServicesProvider.FirebaseClient.Authorize(); });

                    if (!UIHelpers.IsViewControllerVisible(this))
                        return;

                    if (ServicesProvider.FirebaseClient.User == null)
                    {
                        this.SubmitButtonClickRequlator?.Reset(nameof(ServiceSubmitUIButton_TouchUpInside));
                        ServiceRequestButtonStopLoading();
                        ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.GeneralErrorMessage);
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

        public async Task RequestService(string actionData)
        {
            try
            {
                var appCenterInstallId = (UIApplication.SharedApplication.Delegate as AppDelegate)?.InstallationId;

                var reservationCode = (await SecureStorage.GetAsync("ReservationCode")).ToString();
                var roomNumber = (await SecureStorage.GetAsync("RoomNumber")).ToString();

                this.BasicServiceRequest = BasicServiceRequestModelsFactory.NewServiceRequest(appCenterInstallId, reservationCode, roomNumber, actionData);

                //Get RealTime mode 
                string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
                Dictionary<string, string> headers = new Dictionary<string, string>();
                headers.Add("ServerAPIToken", serverAPIToken);

                //Check the Cache first for the Hotelconfiguration object - if not exists make the web request and store it
                string hotelConfigurationJsonString = ServicesProvider.Cache.Get(Enums.CacheItem.HotelConfiguration.ToString());
                if (string.IsNullOrEmpty(hotelConfigurationJsonString))
                {
                    Tuple<bool, string, HttpStatusCode?> isRealTimeResult = await iOSUtils.GetJsonAsync(Urls.GetHotelConfiguration(), CancellationToken.None, headers);

                    bool requestSuccess = isRealTimeResult.Item1;
                    hotelConfigurationJsonString = isRealTimeResult.Item2;

                    if (requestSuccess)
                    {
                        ServicesProvider.Cache.Set(Enums.CacheItem.HotelConfiguration.ToString(), hotelConfigurationJsonString, TimeSpan.FromDays(365));
                    }
                }

                bool isRealTime = false;
                if (!string.IsNullOrEmpty(hotelConfigurationJsonString))
                {
                    HotelConfiguration hotelConfiguration = JsonConvert.DeserializeObject<HotelConfiguration>(hotelConfigurationJsonString);
                    hotelConfiguration.ServicesConfiguration.TryGetValue(this.ServiceType, out bool isRelaTimeValue);
                    isRealTime = isRelaTimeValue;
                }

                this.BasicServiceRequest.Status = isRealTime ? Enums.BasicServiceRequestsStatus.Received : Enums.BasicServiceRequestsStatus.Keep;

                DatabaseReference databaseReference = ServicesProvider.FirebaseClient.Instance.GetReferenceFromUrl(Utils.GetServiceRequestUrl(this.ServiceRequestCollectionName));

                DatabaseReference childReference = databaseReference.GetChildByAutoId();

                childReference.SetValue(BasicServiceRequestModelsFactory.ToMutableDictionary(this.BasicServiceRequest));

                this.BasicServiceRequest.Key = childReference.Key;

                if (string.IsNullOrEmpty(this.BasicServiceRequest.Key))
                {
                    Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(() =>
                    {
                        if (!UIHelpers.IsViewControllerVisible(this))
                            return;

                        this.SubmitButtonClickRequlator?.Reset(nameof(ServiceSubmitUIButton_TouchUpInside));
                        ServiceRequestButtonStopLoading();
                        ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.GeneralErrorMessage);
                    });

                    return;
                }

                //Send Notification Partner
                _ = Task.Run(async () =>
                {
                    await SendNotificationBasicServiceRequestPartner(Utils.GetServiceType(this.ServiceRequestCollectionName), this.BasicServiceRequest.Key);
                });

                if (isRealTime)
                {
                    HandleFirebaseServiceRequestResponse();
                }
                else
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        if (!UIHelpers.IsViewControllerVisible(this))
                            return;

                        ServiceRequestButtonStopLoading();

                        string message = $"{iOSConstants.GeneralThankYouMessage} \n {Constants.HotelName} {iOSConstants.YouWillBeNotifiedForYourUpcomingRequest}";

                        UIUserNotificationType settings = UIApplication.SharedApplication.CurrentUserNotificationSettings.Types;
                        bool pushNotificationsEnabled = settings != UIUserNotificationType.None;

                        if (pushNotificationsEnabled)
                        {
                            ServicesProvider.AlertProvider.Show(message);
                        }
                        else
                        {
                            message += $"\n\n " + string.Format(iOSConstants.EnablePushNotifications, Constants.HotelName);
                            ServicesProvider.AlertProvider.Show(message, new OpenApplicationSettingsClickListener());
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    if (!UIHelpers.IsViewControllerVisible(this))
                        return;

                    this.SubmitButtonClickRequlator?.Reset(nameof(ServiceSubmitUIButton_TouchUpInside));
                    ServiceRequestButtonStopLoading();
                    ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.GeneralErrorMessage);
                });
            }
        }

        private void HandleFirebaseServiceRequestResponse()
        {
            CreateServiceRequestSubscription();

            this.FirebaseStatusDatabaseReference?.RemoveAllObservers();

            this.FirebaseStatusDatabaseReference = ServicesProvider.FirebaseClient.Instance.GetReferenceFromUrl(Utils.GetServiceRequestUrl(this.ServiceRequestCollectionName)).GetChild(this.BasicServiceRequest.Key).GetChild("Status");

            this.FirebaseStatusDatabaseReference.ObserveEvent(DataEventType.Value, snapshot =>
            {
                BasicServiceRequest basicServiceRequest = BasicServiceRequestModelsFactory.FromStatusAndKey((snapshot.GetValue()).ToString(), this.BasicServiceRequest.Key);

                this.BasicServiceRequest.Status = basicServiceRequest.Status;

                if (basicServiceRequest.Status == Enums.BasicServiceRequestsStatus.Received)
                {

                }
                else if (basicServiceRequest.Status == Enums.BasicServiceRequestsStatus.SystemCanceled)
                {

                }
                else
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        ServiceRequestButtonStopLoading();
                    });

                    this.ServiceRequestSubject?.OnNext(this.BasicServiceRequest);
                }
            });
        }

        private async Task SendNotificationBasicServiceRequestPartner(string serviceType, string key)
        {
            try
            {
                var serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");

                var headers = new Dictionary<string, string>();
                headers.Add("ServerAPIToken", serverAPIToken);

                await iOSUtils.GetJson(Urls.GetSendBasicServiceRequestNotificationToPartnerUrl(serviceType, key), CancellationToken.None, headers);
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

            Func<Exception, IObservable<BasicServiceRequest>> myExceptionHandler = (ex) =>
            {
                if (ex is TimeoutException)
                {
                    this.ServiceRequestNoPartnerResponseEllapsedTime += 15;
                    var minutes = (TimeSpan.FromSeconds(this.ServiceRequestNoPartnerResponseEllapsedTime)).Minutes;
                    var keepwaiting = minutes < 3;

                    Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(() =>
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

                            var message = "{0} passed and the hotel staff is not responding. \n We can keep your keep your request and notify you upon response or discard it.";

                            if (this.ServiceRequestDialog != null && UIHelpers.IsViewControllerVisible(this.ServiceRequestDialog))
                            {
                                this.ServiceRequestDialog.SetMessageAndAnimation(String.Format(message, replacementmessage), cancelAnimation: false);
                            }
                            else
                            {
                                this.ServiceRequestDialog?.DismissViewController(false, null);
                                this.ServiceRequestDialog = CustomAlertViewController.Create();
                                this.ServiceRequestDialog.Show(String.Format(message, "15 seconds"),
                                                                "DISCARD", "KEEP", "transfer_request_loading",
                                                                new ServiceAlertDialogClickListener(this, null), false);
                            }
                        }
                        //After 3 minutes do not let the user wait any more - promt cancel dialog
                        else
                        {
                            var message = "Seems that the hotel staff is not available at the moment. \n We can keep your keep your request and notify you upon response or discard it.";

                            if (this.ServiceRequestDialog != null && UIHelpers.IsViewControllerVisible(this.ServiceRequestDialog))
                            {
                                this.ServiceRequestDialog.SetMessageAndAnimation(message, cancelAnimation: true);
                            }
                            else
                            {
                                this.ServiceRequestDialog?.DismissViewController(false, null);
                                this.ServiceRequestDialog = CustomAlertViewController.Create();
                                this.ServiceRequestDialog.Show(message,
                                                                "DISCARD", "KEEP", "transfer_request_loading",
                                                                new ServiceAlertDialogClickListener(this, null), false);
                            }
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

            this.ServiceRequestObservable = this.ServiceRequestSubject.AsObservable()
            .Timeout(TimeSpan.FromSeconds(15))
            .Catch(myExceptionHandler);

            MainThread.BeginInvokeOnMainThread(() =>
            {
                this.ServiceRequestSubscription = this.ServiceRequestObservable.SubscribeOn(TaskPoolScheduler.Default).ObserveOn(SynchronizationContext.Current)
                .Subscribe(onNext: (response) =>
                {
                    //Hide any timeout pop ups 
                    this.ServiceRequestDialog = this.ServiceRequestDialog ?? CustomAlertViewController.Create();

                    if (response.Status == Enums.BasicServiceRequestsStatus.Accepted)
                    {
                        DisposeFirebaseSubscriptions();
                        DisposeServiceRequestSubscriptions();

                        var message = "Hotel stuff Accepted your request!";

                        if (this.ServiceRequestDialog != null && UIHelpers.IsViewControllerVisible(this.ServiceRequestDialog))
                        {
                            this.ServiceRequestDialog.SetMessagePositiveButtonTextAnimationAndListener(message, "OK", true, new ServiceAlertDialogClickListener(this, response.Status));
                            this.ServiceRequestDialog.SetAnimationAndPlay("requested_service_accepted");
                            this.ServiceRequestDialog.SetNegativeButtonText(null);
                        }
                        else
                        {
                            this.ServiceRequestDialog?.DismissViewController(false, null);
                            this.ServiceRequestDialog = CustomAlertViewController.Create();
                            this.ServiceRequestDialog.Show(message, "OK!", string.Empty, "transfer_request_loading", new ServiceAlertDialogClickListener(this, response.Status), true);
                            this.ServiceRequestDialog.SetAnimationAndPlay("requested_service_accepted");
                        }
                    }
                    else if (response.Status == Enums.BasicServiceRequestsStatus.Received)
                    {

                    }
                    else if (response.Status == Enums.BasicServiceRequestsStatus.SystemCanceled)
                    {

                    }
                    else if (response.Status == Enums.BasicServiceRequestsStatus.Declined)
                    {
                        DisposeFirebaseSubscriptions();
                        DisposeServiceRequestSubscriptions();

                        var message = "Hotel stuff Declined your request";

                        if (this.ServiceRequestDialog != null && UIHelpers.IsViewControllerVisible(this.ServiceRequestDialog))
                        {
                            this.ServiceRequestDialog.SetMessagePositiveButtonTextAnimationAndListener(message, "OK", true, new ServiceAlertDialogClickListener(this, response.Status));
                            this.ServiceRequestDialog.SetAnimationAndPlay("requested_service_declined");
                            this.ServiceRequestDialog.SetNegativeButtonText(null);
                        }
                        else
                        {
                            this.ServiceRequestDialog?.DismissViewController(false, null);
                            this.ServiceRequestDialog = CustomAlertViewController.Create();
                            this.ServiceRequestDialog.Show(message, "OK", string.Empty, "transfer_request_loading", new ServiceAlertDialogClickListener(this, response.Status), true);
                            this.ServiceRequestDialog.SetAnimationAndPlay("requested_service_declined");
                        }
                    }
                });
            });
        }

        public void DisposeServiceRequestSubscriptions()
        {
            this.ServiceRequestSubject?.Dispose();
            this.ServiceRequestSubject = null;

            this.ServiceRequestObservable = null;

            this.ServiceRequestSubscription?.Dispose();
            this.ServiceRequestSubscription = null;
        }

        public void DisposeFirebaseSubscriptions()
        {
            this.FirebaseStatusDatabaseReference?.RemoveAllObservers();
            this.FirebaseStatusDatabaseReference = null;
        }

        public override void DisposeSubscriptions()
        {
            this.ServiceSubmitUIButton.TouchUpInside -= ServiceSubmitUIButton_TouchUpInside;

            this.SubmitButtonClickRequlator?.Dispose();
            this.SubmitButtonClickRequlator = null;

            this.ServiceRequestLimitsChecker?.Dispose();
            this.ServiceRequestLimitsChecker = null;

            DisposeServiceRequestSubscriptions();
            DisposeFirebaseSubscriptions();

            this.ServiceRequestDialog?.DismissViewController(false, null);
            ServiceRequestButtonStopLoading();
            base.DisposeSubscriptions();
        }

        public override void Activated()
        {
            BindSubscriptions();
            InitFlow();
            base.Activated();
        }

        public override void DeActivated()
        {
            CancelBasicServiceRequestOnBackground();
            DisposeSubscriptions();
            base.DeActivated();
        }

        private void CancelCurrentServiceRequest()
        {
            if (this.BasicServiceRequest?.Key == null)
                return;

            string hotelConfigurationJsonString = ServicesProvider.Cache.Get(Enums.CacheItem.HotelConfiguration.ToString());
            if (string.IsNullOrEmpty(hotelConfigurationJsonString))
                return;

            HotelConfiguration servicesConfiguration = JsonConvert.DeserializeObject<HotelConfiguration>(hotelConfigurationJsonString);
            servicesConfiguration.ServicesConfiguration.TryGetValue(this.ServiceType, out bool isRealTimeValue);
            bool isRealTime = isRealTimeValue;

            //Non Real Time Requests are not canceled
            if (!isRealTime)
                return;
            Enums.BasicServiceRequestsStatus cancellableStatus = Enums.BasicServiceRequestsStatus.Received;

            if (this.BasicServiceRequest.Status == cancellableStatus)
            {
                UpdateBasicServiceRequestStatus(Enums.BasicServiceRequestsStatus.UserCanceled);
            }
        }

        private void CancelBasicServiceRequestOnBackground()
        {
            try
            {
                Task.Run(async () =>
                {
                    if (this.BasicServiceRequest?.Key == null)
                        return;

                    string hotelConfigurationJsonString = ServicesProvider.Cache.Get(Enums.CacheItem.HotelConfiguration.ToString());
                    if (string.IsNullOrEmpty(hotelConfigurationJsonString))
                        return;

                    HotelConfiguration servicesConfiguration = JsonConvert.DeserializeObject<HotelConfiguration>(hotelConfigurationJsonString);
                    servicesConfiguration.ServicesConfiguration.TryGetValue(this.ServiceType, out bool isRealTimeValue);
                    bool isRealTime = isRealTimeValue;

                    //Non Real Time Requests are not canceled
                    if (!isRealTime)
                        return;

                    Enums.BasicServiceRequestsStatus cancellableStatus = Enums.BasicServiceRequestsStatus.Received;

                    if (this.BasicServiceRequest.Status == cancellableStatus)
                    {
                        nint iOSTaskId = default;
                        iOSTaskId = UIApplication.SharedApplication.BeginBackgroundTask("CancelBasicServiceRequest", expirationHandler: () =>
                        {
                            Analytics.TrackEvent("Canceling Basic Service Request on background expired");
                            UIApplication.SharedApplication.EndBackgroundTask(iOSTaskId);
                        });

                        string firebaseUserToken = string.Empty;
                        ServicesProvider.FirebaseClient.User.GetIdToken(new Firebase.Auth.AuthTokenHandler((token, error) => { firebaseUserToken = token; }));

                        var serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");

                        var headers = new Dictionary<string, string>();
                        headers.Add("ServerAPIToken", serverAPIToken);
                        headers.Add("FirebaseUserToken", firebaseUserToken);

                        string updateMealRequestStatusURL = Urls.GetBasicServiceStatusUpdateUrl(Utils.GetServiceType(this.ServiceRequestCollectionName), this.BasicServiceRequest.Key, ((int)Enums.BasicServiceRequestsStatus.UserCanceled).ToString(), "NaN");

                        await iOSUtils.GetJson(updateMealRequestStatusURL, CancellationToken.None, headers);

                        UIApplication.SharedApplication.EndBackgroundTask(iOSTaskId);
                    }
                });
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        private void UpdateBasicServiceRequestOnBackground(Enums.BasicServiceRequestsStatus status)
        {
            try
            {
                Task.Run(async () =>
                {
                    if (this.BasicServiceRequest?.Key != null)
                    {
                        nint iOSTaskId = default;
                        iOSTaskId = UIApplication.SharedApplication.BeginBackgroundTask("CancelBasicServiceRequest", expirationHandler: () =>
                        {
                            Analytics.TrackEvent("Updating Basic Service Request on background expired");
                            UIApplication.SharedApplication.EndBackgroundTask(iOSTaskId);
                        });

                        string firebaseUserToken = string.Empty;
                        ServicesProvider.FirebaseClient.User.GetIdToken(new Firebase.Auth.AuthTokenHandler((token, error) => { firebaseUserToken = token; }));

                        var serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");

                        var headers = new Dictionary<string, string>();
                        headers.Add("ServerAPIToken", serverAPIToken);
                        headers.Add("FirebaseUserToken", firebaseUserToken);

                        string updateMealRequestStatusURL = Urls.GetBasicServiceStatusUpdateUrl(Utils.GetServiceType(this.ServiceRequestCollectionName), this.BasicServiceRequest.Key, ((int)status).ToString(), "NaN");

                        await iOSUtils.GetJson(updateMealRequestStatusURL, CancellationToken.None, headers);

                        UIApplication.SharedApplication.EndBackgroundTask(iOSTaskId);
                    }
                });
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        public void ServiceRequestButtonStopLoading()
        {
            this.ServiceActivityIndicator.StopAnimating();
            this.ServiceActivityIndicator.Hidden = true;
        }

        public void ServiceRequestButtonStartLoading()
        {
            this.ServiceActivityIndicator.StartAnimating();
            this.ServiceActivityIndicator.Hidden = false;
        }

        private void UpdateBasicServiceRequestStatus(Enums.BasicServiceRequestsStatus newStatus)
        {
            ServicesProvider.FirebaseClient.User.GetIdToken(new Firebase.Auth.AuthTokenHandler((token, error) =>
            {
                Task.Run(async () =>
                {
                    var firebaseUserToken = token;
                    var serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");

                    var headers = new System.Collections.Generic.Dictionary<string, string>();
                    headers.Add("ServerAPIToken", serverAPIToken);
                    headers.Add("FirebaseUserToken", firebaseUserToken);

                    string updateBasicServiceStatusURL = Urls.GetBasicServiceStatusUpdateUrl(Utils.GetServiceType(this.ServiceRequestCollectionName), this.BasicServiceRequest.Key, ((int)newStatus).ToString(), "NaN");

                    await iOSUtils.GetJson(updateBasicServiceStatusURL, CancellationToken.None, headers);
                });

            }));
        }

        private async Task<bool> UpdateBasicServiceRequestStatusAsync(Enums.BasicServiceRequestsStatus newStatus)
        {
            try
            {
                string updateBasicServiceStatusURL = Urls.GetBasicServiceStatusUpdateUrl(Utils.GetServiceType(this.ServiceRequestCollectionName), this.BasicServiceRequest.Key, ((int)newStatus).ToString(), "NaN");

                string firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();
                string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");

                var headers = new Dictionary<string, string>();
                headers.Add("ServerAPIToken", serverAPIToken);
                headers.Add("FirebaseUserToken", firebaseUserToken);

                bool response = await Helpers.iOSUtils.GetAsync(updateBasicServiceStatusURL, CancellationToken.None, headers);

                return response;
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
                return false;
            }
        }

        public void HandleServiceRequestDialogSelection(Enums.BasicServiceRequestsStatus action)
        {
            switch (action)
            {
                case Enums.BasicServiceRequestsStatus.Accepted:
                    {
                        this.Completed = true;
                        InitFlow();
                        break;
                    }

                case Enums.BasicServiceRequestsStatus.UserCanceled:

                    //Pressed Cancel - do not wait any more and cancel the request
                    DisposeFirebaseSubscriptions();

                    //Update the status of the service request to canceled
                    UpdateBasicServiceRequestOnBackground(Enums.BasicServiceRequestsStatus.UserCanceled);

                    DisposeServiceRequestSubscriptions();

                    ServiceRequestButtonStopLoading();

                    this.Completed = true;
                    InitFlow();

                    break;
                case Enums.BasicServiceRequestsStatus.Keep:

                    //Pressed Keep
                    DisposeFirebaseSubscriptions();

                    ServiceRequestButtonStartLoading();

                    //Update the status of the service request to Keep
                    Task.Run(async () =>
                    {
                        bool result = await UpdateBasicServiceRequestStatusAsync(Enums.BasicServiceRequestsStatus.Keep);
                        if (result)
                        {
                            if (this.BasicServiceRequest != null)
                                this.BasicServiceRequest.Status = Enums.BasicServiceRequestsStatus.Keep;

                            MainThread.BeginInvokeOnMainThread(() =>
                            {
                                if (!UIHelpers.IsViewControllerVisible(this))
                                    return;

                                ServiceRequestButtonStopLoading();

                                //TTGSnackbar messageSnackbar = new TTGSnackbar($"{Constants.HotelName} will notify you about your request.")
                                //{
                                //    Duration = TimeSpan.FromDays(365),
                                //    BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                                //};

                                //messageSnackbar.ActionText = "OK";
                                //messageSnackbar.ActionTextColor = UIColor.White;
                                //messageSnackbar.ActionBlock = (snackBar) =>
                                //{
                                //    this.Completed = true;
                                //    snackBar.Dismiss();
                                //    InitFlow();
                                //};
                                //messageSnackbar.Show();

                            });
                        }
                        else
                        {
                            this.SubmitButtonClickRequlator.Reset(nameof(ServiceSubmitUIButton_TouchUpInside));

                            MainThread.BeginInvokeOnMainThread(() =>
                            {
                                ServiceRequestButtonStopLoading();
                            });
                        }
                    });

                    this.ServiceRequestNoPartnerResponseEllapsedTime = default(int);

                    DisposeServiceRequestSubscriptions();

                    break;
                case Enums.BasicServiceRequestsStatus.Declined:
                    {
                        //The stuff denied the request
                        this.SubmitButtonClickRequlator.Reset(nameof(ServiceSubmitUIButton_TouchUpInside));

                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            ServiceRequestButtonStopLoading();
                        });
                        break;
                    }
            }

            this.ServiceRequestDialog?.DismissViewController(false, null);
            this.ServiceRequestDialog = null;
        }

        public void HandleRequestedServices(Type type, List<IRequestModel> serviceModels)
        {
            if (!UIHelpers.IsViewControllerVisible(this))
                return;

            if (!this.ServiceRequestLimitsChecker.IsServiceRequestLimitReached(serviceModels))
            {
                string actionData = this.GetActionData();
                _ = Task.Run(async () =>
                {
                    await RequestService(actionData);
                });
            }
            else
            {
                //TTGSnackbar messageSnackbar = new TTGSnackbar(iOSConstants.ServiceRequestLimitReached)
                //{
                //    Duration = TimeSpan.FromSeconds(Constants.AlertShowDurationSecondsShort),
                //    BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                //};           
                //messageSnackbar.Show();

                this.SubmitButtonClickRequlator.Reset(nameof(ServiceSubmitUIButton_TouchUpInside));

                ServiceRequestButtonStopLoading();
            }
        }

        private class ServiceAlertDialogClickListener : IOnClickListener
        {
            private WeakReference<BasicServiceViewController> WeakServiceRequestBasketViewController;
            private Enums.BasicServiceRequestsStatus? Action;

            public ServiceAlertDialogClickListener(BasicServiceViewController serviceRequestBasketViewController, Enums.BasicServiceRequestsStatus? action)
            {
                this.WeakServiceRequestBasketViewController = new WeakReference<BasicServiceViewController>(serviceRequestBasketViewController);
                this.Action = action;
            }

            public void OnClick(object input)
            {
                this.WeakServiceRequestBasketViewController.TryGetTarget(out BasicServiceViewController serviceRequestBasketViewController);

                if (this.Action != null)
                {
                    serviceRequestBasketViewController?.HandleServiceRequestDialogSelection((Enums.BasicServiceRequestsStatus)this.Action);
                }
                else
                {
                    string stringAction = input.ToString();
                    if (stringAction == "DISCARD")
                    {
                        serviceRequestBasketViewController?.HandleServiceRequestDialogSelection(Enums.BasicServiceRequestsStatus.UserCanceled);
                    }
                    else if (stringAction == "KEEP")
                    {
                        serviceRequestBasketViewController?.HandleServiceRequestDialogSelection(Enums.BasicServiceRequestsStatus.Keep);
                    }
                }
            }
        }

        public class OpenApplicationSettingsClickListener : IOnClickListener
        {
            public OpenApplicationSettingsClickListener()
            {

            }

            public void OnClick(object input = null)
            {
                try
                {
                    NSString settingsString = UIApplication.OpenSettingsUrlString;
                    NSUrl url = new NSUrl(settingsString);
                    UIApplication.SharedApplication.OpenUrl(url);
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            //Analytics.TrackEvent($"Disposing {iOSUtils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")} :" + nameof(BasicServiceViewController));
            base.Dispose(disposing);
        }

        public void SpecialDispose()
        {
            if (!this.ServiceTitleUILabel.IsDisposedOrNull())
            {
                this.ServiceTitleUILabel?.Dispose();
                this.ServiceTitleUILabel = null;
            }

            if (!this.ServiceSubmitUIButton.IsDisposedOrNull())
            {
                this.ServiceSubmitUIButton?.Dispose();
                this.ServiceSubmitUIButton = null;
            }
        }       
    }
}
