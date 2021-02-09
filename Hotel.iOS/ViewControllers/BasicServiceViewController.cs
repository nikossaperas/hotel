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
using Microsoft.AppCenter.Analytics;
using System.Collections.Generic;
using TTGSnackBar;

namespace Hotel.iOS.ViewControllers
{
    public abstract class BasicServiceViewController : AbstractViewController
    {
        public virtual string ServiceTitle { get; set; }
        public virtual string ServiceRequest { get; set; }
        public virtual string ServiceTitleUILabelText { get; set; }

        private IDisposable ServiceRequestClickObservable { get; set; }
        private BasicServiceRequest BasicServiceRequest { get; set; }

        public virtual UILabel ServiceTitleUILabel { get; set; }
        public virtual UIButton ServiceSubmitUIButton { get; set; }
       
        public virtual UIActivityIndicatorView ServiceActivityIndicator { get; set; }
        public virtual string GetActionData() { return null; }
        public virtual void InitializeServiceControlls() { }
        public virtual void ResetServiceViewController() { }

        private DatabaseReference FirebaseStatusDatabaseReference { get; set; }

        public Subject<BasicServiceRequest> ServiceRequestSubject { get; set; }

        private int ServiceRequestNoPartnerResponseEllapsedTime = default(int);
        private CustomAlertViewController ServiceRequestDialog { get; set; }

        private IObservable<BasicServiceRequest> ServiceRequestObservable { get; set; }
        private IDisposable ServiceRequestSubscription { get; set; }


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
            if(this.ServiceTitleUILabel!=null)
            {
                this.ServiceTitleUILabel.Text = this.ServiceTitleUILabelText;
            }            
        }        

        public override void ViewWillAppear(bool animated)
        {
            base.ViewWillAppear(animated);
            this.NavigationController.NavigationBar.Hidden = false;
            BindSubscriptions();
        }

        public override void ViewWillDisappear(bool animated)
        {
            CancelCurrentServiceRequest();
            DisposeSubscriptions();
            base.ViewWillDisappear(animated);            
        }

        public override void BindSubscriptions()
        {

            this.ServiceRequestClickObservable = this.ServiceRequestClickObservable ?? Observable.FromEventPattern(
                   handler => this.ServiceSubmitUIButton.TouchUpInside += handler,
                   handler => this.ServiceSubmitUIButton.TouchUpInside -= handler)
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

            base.BindSubscriptions();
        }

        public async Task SubmitServiceRequest()
        {
            if (this.ServiceActivityIndicator.IsAnimating)
                return;

            if (string.IsNullOrEmpty(this.GetActionData()))
                return;

            InvokeOnMainThread(() =>
            {
                ServiceRequestButtonStartLoading();
            });                        

            if (!(await Common.ValidReservation()))
            {
                InvokeOnMainThread(() =>
                {
                    ServiceRequestButtonStopLoading();
                    ServicesProvider.AlertProvider.Show(iOSConstants.PleaseVerifyYourReservationFirst);
                });
            }
            else if (await Common.HasReservationExpired())
            {
                InvokeOnMainThread(() =>
                {
                    ServiceRequestButtonStopLoading();
                    ServicesProvider.AlertProvider.Show(iOSConstants.PassedServicesDates);
                });
            }
            else
            {  
                if (ServicesProvider.FirebaseClient.User == null)
                {
                    await ServicesProvider.FirebaseClient.Authorize();

                    if (!UIHelpers.IsViewConstrollerVisible(this))
                    {
                        InvokeOnMainThread(() =>
                        {
                            ServiceRequestButtonStopLoading();
                        });                            
                        return;
                    }

                    if (ServicesProvider.FirebaseClient.User == null)
                    {
                        InvokeOnMainThread(() =>
                        {
                            ServiceRequestButtonStopLoading();
                            ServicesProvider.AlertProvider.Show(iOSConstants.GeneralErrorMessage);
                        });
                    }
                    else
                    {
                        InvokeOnMainThread(async () =>
                        {
                            await RequestService();
                        });
                    }
                }
                else
                {
                    InvokeOnMainThread(async () =>
                    {
                        await RequestService();
                    });
                }
            }

        }

        public async Task RequestService()
        {
            var appCenterInstallId = (UIApplication.SharedApplication.Delegate as AppDelegate)?.InstallationId;

            var reservationCode = (await SecureStorage.GetAsync("ReservationCode")).ToString();
            var roomNumber = (await SecureStorage.GetAsync("RoomNumber")).ToString();
            var email = (await SecureStorage.GetAsync("Email")).ToString();
            var userIdentifier = Common.GetUserIdentifier(roomNumber, email);

            var actionData = this.GetActionData();

            this.BasicServiceRequest = BasicServiceRequestModelsFactory.NewServiceRequest(appCenterInstallId, reservationCode,int.Parse(roomNumber),userIdentifier, actionData);
            
            try
            {
                var databaseReference = ServicesProvider.FirebaseClient.Instance.GetReferenceFromUrl(Utils.GetServiceRequestUrl(this.ServiceRequest));

                var childReference = databaseReference.GetChildByAutoId();

                childReference.SetValue(BasicServiceRequestModelsFactory.ToMutableDictionary(this.BasicServiceRequest));

                this.BasicServiceRequest.Key = childReference.Key;

                HandleFirebaseServiceRequestResponse();
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
                ServiceRequestButtonStopLoading();
                ServicesProvider.AlertProvider.Show(iOSConstants.GeneralErrorMessage);
            }
        }

        private void HandleFirebaseServiceRequestResponse()
        {
            Task.Run(async () =>
            {
                await SendNotificationBasicServiceRequestPartner(Utils.GetServiceRequestUrl(this.ServiceRequest), this.BasicServiceRequest.Key);
            });

            CreateServiceRequestSubscription(this.BasicServiceRequest.Key);

            this.FirebaseStatusDatabaseReference?.RemoveAllObservers();

            this.FirebaseStatusDatabaseReference = ServicesProvider.FirebaseClient.Instance.GetReferenceFromUrl(Utils.GetServiceRequestUrl(this.ServiceRequest)).GetChild(this.BasicServiceRequest.Key).GetChild("Status");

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
                    ServiceRequestButtonStopLoading();
                    this.ServiceRequestSubject?.OnNext(this.BasicServiceRequest);
                }
            });
        }

        private async Task SendNotificationBasicServiceRequestPartner(string serviceType,string key)
        {
            try
            {
                var serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
                var firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();

                var headers = new System.Collections.Generic.Dictionary<string, string>();
                headers.Add("ServerAPIToken", serverAPIToken);
                headers.Add("FirebaseUserToken", firebaseUserToken);

                await iOSUtils.GetJson(Urls.GetSendBasicServiceRequestNotificationToPartnerUrl(serviceType,key), CancellationToken.None, headers);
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

            Func<Exception, IObservable<BasicServiceRequest>> myExceptionHandler = (ex) =>
            {
                if (ex is TimeoutException)
                {
                    this.ServiceRequestNoPartnerResponseEllapsedTime += 15;
                    var minutes = (TimeSpan.FromSeconds(this.ServiceRequestNoPartnerResponseEllapsedTime)).Minutes;
                    var keepwaiting = minutes < 3;

                    InvokeOnMainThread(() =>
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

                            if (this.ServiceRequestDialog != null && UIHelpers.IsViewConstrollerVisible(this.ServiceRequestDialog))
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

                            if (this.ServiceRequestDialog != null && UIHelpers.IsViewConstrollerVisible(this.ServiceRequestDialog))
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

            InvokeOnMainThread(() =>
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

                        if (this.ServiceRequestDialog != null && UIHelpers.IsViewConstrollerVisible(this.ServiceRequestDialog))
                        {
                            this.ServiceRequestDialog.SetMessagePositiveButtonTextAnimationAndListener(message, "OK", true, new ServiceAlertDialogClickListener(this, response.Status));
                            this.ServiceRequestDialog.SetNegativeButtonText(null);
                        }
                        else
                        {
                            this.ServiceRequestDialog?.DismissViewController(false, null);
                            this.ServiceRequestDialog = CustomAlertViewController.Create();
                            this.ServiceRequestDialog.Show(message, "OK!", string.Empty, "transfer_request_loading", new ServiceAlertDialogClickListener(this, response.Status), true);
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

                        if (this.ServiceRequestDialog != null && UIHelpers.IsViewConstrollerVisible(this.ServiceRequestDialog))
                        {
                            this.ServiceRequestDialog.SetMessagePositiveButtonTextAnimationAndListener(message, "OK", true, new ServiceAlertDialogClickListener(this, response.Status));
                            this.ServiceRequestDialog.SetNegativeButtonText(null);
                        }
                        else
                        {
                            this.ServiceRequestDialog?.DismissViewController(false, null);
                            this.ServiceRequestDialog = CustomAlertViewController.Create();
                            this.ServiceRequestDialog.Show(message, "OK", string.Empty, "transfer_request_loading", new ServiceAlertDialogClickListener(this, response.Status), true);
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
            this.ServiceRequestClickObservable?.Dispose();
            this.ServiceRequestClickObservable = null;

            DisposeServiceRequestSubscriptions();

            DisposeFirebaseSubscriptions();

            this.ServiceRequestDialog?.DismissViewController(false, null);

            ServiceRequestButtonStopLoading();

            base.DisposeSubscriptions();
        }

        public override void Activated()
        {           
            BindSubscriptions();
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
            if(this.BasicServiceRequest!=null && this.BasicServiceRequest.Key!=null && this.BasicServiceRequest.Status == Enums.BasicServiceRequestsStatus.Received)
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
                    var iOSTaskId = UIApplication.SharedApplication.BeginBackgroundTask("CancelMealServiceRequest", ExpirationHandler);

                    string firebaseUserToken = string.Empty;
                    ServicesProvider.FirebaseClient.User.GetIdToken(new Firebase.Auth.AuthTokenHandler((token, error) => { firebaseUserToken = token; }));

                    var serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");

                    var headers = new Dictionary<string, string>();
                    headers.Add("ServerAPIToken", serverAPIToken);
                    headers.Add("FirebaseUserToken", firebaseUserToken);

                    string updateMealRequestStatusURL = Urls.GetBasicServiceStatusUpdateUrl(Utils.GetServiceType(this.ServiceRequest),this.BasicServiceRequest.Key, ((int)Enums.BasicServiceRequestsStatus.UserCanceled).ToString(), "NaN");

                    await Helpers.iOSUtils.GetJson(updateMealRequestStatusURL, CancellationToken.None, headers);


                    UIApplication.SharedApplication.EndBackgroundTask(iOSTaskId);
                });
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        private void ExpirationHandler()
        {
            Analytics.TrackEvent("Canceling Basic Service Request on background expired");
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
            ServicesProvider.FirebaseClient.User.GetIdToken(new Firebase.Auth.AuthTokenHandler((token, error) => {

                Task.Run(async () =>
                {
                    var firebaseUserToken = token;
                    var serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");

                    var headers = new System.Collections.Generic.Dictionary<string, string>();
                    headers.Add("ServerAPIToken", serverAPIToken);
                    headers.Add("FirebaseUserToken", firebaseUserToken);

                    string updateBasicServiceStatusURL = Urls.GetBasicServiceStatusUpdateUrl(Utils.GetServiceType(this.ServiceRequest), this.BasicServiceRequest.Key, ((int)newStatus).ToString(), "NaN");

                    await Helpers.iOSUtils.GetJson(updateBasicServiceStatusURL, CancellationToken.None, headers);
                });

            }));
        }

        private async Task<bool> UpdateBasicServiceRequestStatusAsync(Enums.BasicServiceRequestsStatus newStatus)
        {
            try
            {
                string updateBasicServiceStatusURL = Urls.GetBasicServiceStatusUpdateUrl(Utils.GetServiceType(this.ServiceRequest), this.BasicServiceRequest.Key, ((int)newStatus).ToString(), "NaN");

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
                        this.ResetServiceViewController();
                        break;
                    }
                    
                case Enums.BasicServiceRequestsStatus.UserCanceled:

                    //Pressed Cancel - do not wait any more and cancel the request
                    DisposeFirebaseSubscriptions();

                    //Update the status of the service request to canceled
                    UpdateBasicServiceRequestStatus(Enums.BasicServiceRequestsStatus.UserCanceled);

                    this.ServiceRequestNoPartnerResponseEllapsedTime = default(int);

                    DisposeServiceRequestSubscriptions();

                    ServiceRequestButtonStopLoading();

                    break;
                case Enums.BasicServiceRequestsStatus.Keep:

                    //Pressed Keep
                    DisposeFirebaseSubscriptions();

                    //Update the status of the service request to Keep
                    Task.Run(async () => {

                        bool result = await UpdateBasicServiceRequestStatusAsync(Enums.BasicServiceRequestsStatus.Keep);
                        if (result)
                        {
                            InvokeOnMainThread(() =>
                            {
                                new TTGSnackbar($"{Constants.HotelName} will notify you about your request.")
                                {
                                    Duration = TimeSpan.FromSeconds(4),
                                    BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                                }.Show();
                            });
                        }
                    });

                    this.ServiceRequestNoPartnerResponseEllapsedTime = default(int);

                    DisposeServiceRequestSubscriptions();

                    ServiceRequestButtonStopLoading();

                    break;
                case Enums.BasicServiceRequestsStatus.Declined:
                    //The stuff denied the request
                    break;
            }

            this.ServiceRequestDialog?.DismissViewController(false, null);
            this.ServiceRequestDialog = null;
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
                    if(stringAction == "DISCARD")
                    {
                        serviceRequestBasketViewController?.HandleServiceRequestDialogSelection(Enums.BasicServiceRequestsStatus.UserCanceled);
                    }
                    else if(stringAction == "KEEP")
                    {
                        serviceRequestBasketViewController?.HandleServiceRequestDialogSelection(Enums.BasicServiceRequestsStatus.Keep);
                    }
                }
            }
        }       
    }
}
