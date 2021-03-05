using Firebase.Database;
using Foundation;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Hotel.iOS.Factories;
using Hotel.iOS.Helpers;
using Microsoft.AppCenter.Crashes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using System.Threading.Tasks;
using TTGSnackBar;
using UIKit;
using Xamarin.Essentials;

namespace Hotel.iOS
{
    public partial class PaymentMethodSelectionViewController : AbstractViewController
    {
        public string RequestKey;
        public string RequestType;
        private IDisposable _chargeTheRoomClickObservable;
        private IDisposable _creditCardClickObservable;
        private DatabaseQuery _firebaseGetItemQuery;
        private bool _scheduled;
        private TTGSnackbar MessageSnackbar;

        public PaymentMethodSelectionViewController(IntPtr handle) : base(handle)
        {

        }

        public override void ViewDidLoad()
        {
            base.ViewDidLoad();
            Initialize();
        }
        
        private void Initialize()
        {
            var borderColor = UIHelpers.GetCGColorFromRGB(27f, 49f, 71f);
            var borderWidth = 1.0f;

            this.ChargeTheRoomWrapper.Layer.BorderColor = borderColor;
            this.ChargeTheRoomWrapper.Layer.BorderWidth = borderWidth;
            this.ChargeTheRoomWrapper.Layer.CornerRadius = 4;

            this.CreditCardWrapper.Layer.BorderColor = borderColor;
            this.CreditCardWrapper.Layer.BorderWidth = borderWidth;
            this.CreditCardWrapper.Layer.CornerRadius = 4;

            this.Title = "Payment Method Selection";
        }

        public override void Activated()
        {
            InitPaymentMethodSelectionFlow();
            BindSubscriptions();
            base.Activated();
        }

        public override void DeActivated()
        {
            DisposeSubscriptions();
            base.DeActivated();
        }

        public override void ViewWillAppear(bool animated)
        {
            base.ViewWillAppear(animated);
            this.NavigationController.NavigationBar.Hidden = false;
            if (this.NavigationController.NavigationBar.TopItem != null)
            {
                this.NavigationController.NavigationBar.TopItem.Title = "Back";
            }

            InitPaymentMethodSelectionFlow();
            BindSubscriptions();
        }

        public override void ViewDidDisappear(bool animated)
        {
            base.ViewDidDisappear(animated);
            DisposeSubscriptions();
        }

        public override void DisposeSubscriptions()
        {
            this._chargeTheRoomClickObservable?.Dispose();
            this._chargeTheRoomClickObservable = null;

            this._creditCardClickObservable?.Dispose();
            this._creditCardClickObservable = null;

            _firebaseGetItemQuery?.RemoveAllObservers();
            _firebaseGetItemQuery = null;

            this.MessageSnackbar?.Dismiss();
            this.MessageSnackbar = null;

            base.DisposeSubscriptions();
        }

        public override void BindSubscriptions()
        {
            this._chargeTheRoomClickObservable = this._chargeTheRoomClickObservable ?? Observable.FromEventPattern(
               handler => this.ChargeTheRoomButton.TouchUpInside += handler,
               handler => this.ChargeTheRoomButton.TouchUpInside -= handler)
           .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
           .SelectMany(x => x.Take(1))
           .SubscribeOn(TaskPoolScheduler.Default)
           .ObserveOn(SynchronizationContext.Current)
           .Subscribe(onNext: (obj) =>
           {
               DisableChargeTheRoomButton();
               DisableCreditCardButton();
               this.ChargeTheRoomActivityIndicator.StartAnimating();

               Task.Run(() =>
               {
                   ChargeTheRoomRequest();                   
               });
           });


            this._creditCardClickObservable = this._creditCardClickObservable ?? Observable.FromEventPattern(
               handler => this.CreditCardButton.TouchUpInside += handler,
               handler => this.CreditCardButton.TouchUpInside -= handler)
           .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
           .SelectMany(x => x.Take(1))
           .SubscribeOn(TaskPoolScheduler.Default)
           .ObserveOn(SynchronizationContext.Current)
           .Subscribe(onNext: (obj) =>
           {
               GoToPaymentViewController();
           });
        }

        private void GoToTransferInProgressViewController()
        {
            //goto TransferInProgressViewController
            if (!((UIApplication.SharedApplication.Delegate as AppDelegate)?.Window?.RootViewController is MainController mainController))
                return;

            var servicesUiNavigationController = mainController.ViewControllers.ToList().FirstOrDefault(controller => controller.Title == iOSEnums.NavigationControllers.ServicesUINavigationController.ToString());
            var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.TransferInProgressViewController.ToString());

            if (!(targetViewController is TransferInProgressViewController transferInProgressViewController))
                return;

            transferInProgressViewController.CurrentTransferInProgressKey = this.RequestKey;

            var activeViewControllers = (servicesUiNavigationController as UINavigationController)?.ViewControllers?.ToList();
            if (activeViewControllers == null)
                return;

            activeViewControllers.RemoveAt(activeViewControllers.Count - 1);
            (servicesUiNavigationController as UINavigationController)?.SetViewControllers(activeViewControllers.ToArray(), false);
            (servicesUiNavigationController as UINavigationController)?.PushViewController(transferInProgressViewController, true);
        }

        private void GoToPaymentViewController()
        {
            Task.Run(async () =>
            {
                var currentFirebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();
                InvokeOnMainThread(() =>
                {
                    //goto PaymentViewController
                    if (!((UIApplication.SharedApplication.Delegate as AppDelegate)?.Window?.RootViewController is MainController mainController))
                        return;

                    var servicesUiNavigationController = mainController.ViewControllers.ToList().FirstOrDefault(controller => controller.Title == iOSEnums.NavigationControllers.ServicesUINavigationController.ToString());
                    var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.PaymentViewController.ToString());

                    if (!(targetViewController is PaymentViewController paymentViewController))
                        return;

                    paymentViewController.RequestKey = this.RequestKey;
                    paymentViewController.RequestType = this.RequestType;
                    paymentViewController.FirebaseUserToken = currentFirebaseUserToken;
                    paymentViewController.ClosePaymentAfterResponse = (!this._scheduled).ToString();

                    var activeViewControllers = (servicesUiNavigationController as UINavigationController)?.ViewControllers?.ToList();
                    if (activeViewControllers == null)
                        return;

                    activeViewControllers.RemoveAt(activeViewControllers.Count - 1);
                    (servicesUiNavigationController as UINavigationController)?.SetViewControllers(activeViewControllers.ToArray(), false);

                    (servicesUiNavigationController as UINavigationController)?.PushViewController(paymentViewController, true);

                });
            });
        }

        private void HandleChargeTheRoom(bool successfullyChargedTheRoom)
        {
            if (successfullyChargedTheRoom)
            {
                string message = null;

                if (this.RequestType == Enums.PaymentType.TransferRequest)
                {
                    message = this._scheduled ? iOSConstants.YouWillBeNotifiedForYourUpcomingTransferRequest : iOSConstants.YourDriverWillStartDrivingShortly;
                }
                else if (this.RequestType == Enums.PaymentType.MealRequest)
                {
                    message = iOSConstants.MealRequestPaymentSuccess;
                }

                if (string.IsNullOrEmpty(message))
                    return;

                InvokeOnMainThread(() =>
                {
                    DisableChargeTheRoomButton();
                    DisableCreditCardButton();
                    this.ChargeTheRoomActivityIndicator.StopAnimating();
                                        
                    this.MessageSnackbar = new TTGSnackbar(message)
                    {
                        Duration = TimeSpan.FromDays(360),//Timeout.InfiniteTimeSpan not working
                        BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                    };
                    this.MessageSnackbar.ActionText = "OK";
                    this.MessageSnackbar.ActionTextColor = UIColor.White;
                    this.MessageSnackbar.ActionBlock = (snackBar) =>
                    {
                        if (this.RequestType == Enums.PaymentType.MealRequest)
                        {
                            snackBar.Dismiss();
                            ServicesProvider.MealRequestBasket.ClearBasket();
                            (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);
                        }
                        else if (this.RequestType == Enums.PaymentType.TransferRequest)
                        {
                            if (this._scheduled)
                            {
                                snackBar.Dismiss();
                                (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);                                
                            }
                            else
                            {
                                GoToTransferInProgressViewController();
                            }
                        }
                    };

                    this.MessageSnackbar.Show();
                });
            }
            else
            {
                InvokeOnMainThread(() =>
                {
                    EnableChargeTheRoomButton();
                    EnableCreditCardButton();
                    this.ChargeTheRoomActivityIndicator.StopAnimating();

                    this.MessageSnackbar = new TTGSnackbar(iOSConstants.GeneralErrorMessage)
                    {
                        Duration = TimeSpan.FromSeconds(4),
                        BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                    };
                    this.MessageSnackbar.ActionTextColor = UIColor.White;
                    this.MessageSnackbar.Show();
                });
            }
        }

        private void ChargeTheRoomRequest()
        {
            try
            {   
                ServicesProvider.FirebaseClient.User.GetIdToken(new Firebase.Auth.AuthTokenHandler(async (token, error) =>
                {
                    string firebaseUserToken = token;
                    string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");

                    Dictionary<string, string>  headers = new Dictionary<string, string>();
                    headers.Add("ServerAPIToken", serverAPIToken);
                    headers.Add("FirebaseUserToken", firebaseUserToken);

                    string chargeTheRoomURL = Urls.GetChargeTheRoomUrl(this.RequestType, this.RequestKey);
                    bool chargeTheRoomResult = await iOSUtils.GetAsync(chargeTheRoomURL, CancellationToken.None, headers);
                    HandleChargeTheRoom(chargeTheRoomResult);
                }));               
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);                
            }
        }

        private void InitPaymentMethodSelectionFlow()
        {
            this.ChargeTheRoomButton.Enabled = false;
            this.CreditCardButton.Enabled = false;
            this.ChargeTheRoomActivityIndicator.StopAnimating();

            this._firebaseGetItemQuery?.RemoveAllObservers();

            switch (this.RequestType)
            {
                case nameof(TransferRequest):
                    {
                        string databaseUrl = Framework.Helpers.Utils.GetServiceRequestUrl<TransferRequest>();

                        this._firebaseGetItemQuery = this._firebaseGetItemQuery ??
                             ServicesProvider.FirebaseClient.Instance
                             .GetReferenceFromUrl(databaseUrl).GetQueryOrderedByKey().GetQueryEqualToValue(new NSString(this.RequestKey)).GetQueryLimitedToFirst(1);

                        this._firebaseGetItemQuery.ObserveSingleEvent(DataEventType.Value, (snapshot) =>
                        {
                            if (snapshot != null && snapshot.HasChildren)
                            {
                                TransferRequest transferRequest = TransferRequestModelsFactory.FromSnapshot(snapshot);
                                HandleTransferRequestItemResponse(transferRequest);
                            }

                        });
                        break;
                    }
                case nameof(MealRequest):
                    {
                        string databaseUrl = Framework.Helpers.Utils.GetServiceRequestUrl<MealRequest>();
                        this._firebaseGetItemQuery = this._firebaseGetItemQuery ??
                             ServicesProvider.FirebaseClient.Instance
                             .GetReferenceFromUrl(databaseUrl).GetQueryOrderedByKey().GetQueryEqualToValue(new NSString(this.RequestKey)).GetQueryLimitedToFirst(1);

                        this._firebaseGetItemQuery.ObserveSingleEvent(DataEventType.Value, (snapshot) =>
                        {
                            if (snapshot != null && snapshot.HasChildren)
                            {
                                MealRequest mealRequest = MealRequestModelsFactory.FromSnapshot(snapshot);
                                HandleMealRequestItemResponse(mealRequest);
                            }
                        });

                        break;
                    }
                default:
                    {
                        break;
                    }
            }
        }

        private void HandleTransferRequestItemResponse(TransferRequest transferRequest)
        {
            this._scheduled = !string.IsNullOrEmpty(transferRequest.ScheduleTime);

            if (transferRequest.Status == Enums.TransferRequestStatus.Paid)
            {
                this.CreditCardButton.Enabled = false;
                this.ChargeTheRoomButton.Enabled = false;
                this.ChargeTheRoomActivityIndicator.StopAnimating();

                InvokeOnMainThread(() =>
                {
                    this.MessageSnackbar = new TTGSnackbar("Request Charged")
                    {
                        Duration = TimeSpan.FromDays(360),//Timeout.InfiniteTimeSpan,
                        BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                    };
                    this.MessageSnackbar.ActionText = "OK";
                    this.MessageSnackbar.ActionTextColor = UIColor.White;
                    this.MessageSnackbar.ActionBlock = (t) => { t.Dismiss(); };

                    this.MessageSnackbar.Show();
                });
            }
            else
            {
                this.CreditCardButton.Enabled = true;
                this.ChargeTheRoomButton.Enabled = true;
                this.ChargeTheRoomActivityIndicator.StopAnimating();
            }
        }

        private void HandleMealRequestItemResponse(MealRequest mealRequest)
        {
            if (mealRequest.Status == Enums.MealRequestStatus.Paid)
            {
                this.CreditCardButton.Enabled = false;
                this.ChargeTheRoomButton.Enabled = false;
                this.ChargeTheRoomActivityIndicator.StopAnimating();

                InvokeOnMainThread(() =>
                {
                    this.MessageSnackbar = new TTGSnackbar("Request Charged")
                    {
                        Duration = TimeSpan.FromDays(360),//Timeout.InfiniteTimeSpan not working
                        BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                    };
                    this.MessageSnackbar.ActionText = "OK";
                    this.MessageSnackbar.ActionTextColor = UIColor.White;
                    this.MessageSnackbar.ActionBlock = (t) => { t.Dismiss(); };

                    this.MessageSnackbar.Show();
                });
            }
            else
            {
                this.CreditCardButton.Enabled = true;
                this.ChargeTheRoomButton.Enabled = true;
                this.ChargeTheRoomActivityIndicator.StopAnimating();
            }
        }

        private void DisableChargeTheRoomButton()
        {
            this.ChargeTheRoomButton.Enabled = false;
            this.ChargeTheRoomButton.Alpha = (nfloat)0.5;
        }

        private void EnableChargeTheRoomButton()
        {
            this.ChargeTheRoomButton.Enabled = true;
            this.ChargeTheRoomButton.Alpha = (nfloat)1.0;
        }

        private void DisableCreditCardButton()
        {
            this.CreditCardButton.Enabled = false;
            this.CreditCardButton.Alpha = (nfloat)0.5;
        }

        private void EnableCreditCardButton()
        {
            this.CreditCardButton.Enabled = true;
            this.CreditCardButton.Alpha = (nfloat)1.0;
        }
    }
}