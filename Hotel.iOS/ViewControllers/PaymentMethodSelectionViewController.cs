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
using System.Reactive.Linq;
using System.Threading;
using System.Threading.Tasks;
//using TTGSnackBar;
using UIKit;
using Xamarin.Essentials;
using Microsoft.AppCenter.Analytics;
using Hotel.iOS.Services;
using Newtonsoft.Json;
using Plugin.Fingerprint;
using Plugin.Fingerprint.Abstractions;

namespace Hotel.iOS
{
    public partial class PaymentMethodSelectionViewController : AbstractViewController
    {
        public string RequestKey;
        public string RequestType;        
        private DatabaseQuery _firebaseGetItemQuery;
        private bool _scheduled;
        private CancellationTokenSource BiometricsCancellationToken { get; set; }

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

            if (this.IsMovingFromParentViewController)
                this.View.DisposeEx();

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

        public override void ViewWillDisappear(bool animated)
        {
            DisposeSubscriptions();

            if (this.IsMovingFromParentViewController)
                this.View.DisposeEx();

            base.ViewWillDisappear(animated);            
        }

        public override void DisposeSubscriptions()
        {
            this.CreditCardButton.TouchUpInside -= CreditCardButton_TouchUpInside;
            this.ChargeTheRoomButton.TouchUpInside -= ChargeTheRoomButton_TouchUpInside;
            
            _firebaseGetItemQuery?.RemoveAllObservers();
            _firebaseGetItemQuery = null;

            this.BiometricsCancellationToken?.Cancel();
            
            base.DisposeSubscriptions();
        }

        public override void BindSubscriptions()
        {
            this.ChargeTheRoomButton.TouchUpInside += ChargeTheRoomButton_TouchUpInside;
            this.CreditCardButton.TouchUpInside += CreditCardButton_TouchUpInside;
        }

        private async void ChargeTheRoomButton_TouchUpInside(object sender, EventArgs e)
        {
            if (await ShouldUseBiometrics())
            {
                var biometricsAuthenticationSuccess = await CheckBiometrics();
                if (!biometricsAuthenticationSuccess)
                {
                    //TTGSnackbar messageSnackBar = new TTGSnackbar("Biometrics Authentication Failed")
                    //{
                    //    Duration = TimeSpan.FromSeconds(Constants.AlertShowDurationSecondsShort),
                    //    BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                    //};
                    //messageSnackBar.Show();

                    return;
                }
            }

            DisableChargeTheRoomButton();
            DisableCreditCardButton();
            this.ChargeTheRoomActivityIndicator.StartAnimating();

            _ = Task.Run(() =>
            {
                ChargeTheRoomRequest();
            });
        }

        private async void CreditCardButton_TouchUpInside(object sender, EventArgs e)
        {
            if (await ShouldUseBiometrics())
            {
                var biometricsAuthenticationSuccess = await CheckBiometrics();
                if (!biometricsAuthenticationSuccess)
                {
                    //TTGSnackbar messageSnackBar = new TTGSnackbar("Biometrics Authentication Failed")
                    //{
                    //    Duration = TimeSpan.FromSeconds(Constants.AlertShowDurationSecondsShort),
                    //    BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                    //};
                    //messageSnackBar.Show();
                    return;
                }
            }

            GoToPaymentViewController();
        }

        private async Task<bool> ShouldUseBiometrics()
        {
            bool areBiometricsAvailable = await CrossFingerprint.Current.IsAvailableAsync();

            if (!areBiometricsAvailable)
                return false;

            string hotelConfigurationJsonString = ServicesProvider.Cache.Get(Enums.CacheItem.HotelConfiguration.ToString());
            if (string.IsNullOrEmpty(hotelConfigurationJsonString))
                return true;//biometrics are avaialable and a configuration issue occured

            HotelConfiguration hotelConfiguration = JsonConvert.DeserializeObject<HotelConfiguration>(hotelConfigurationJsonString);

            bool shouldUseBiometricsFromConfiguration = hotelConfiguration?.PaymentConfiguration?.UseBiometrics ?? true;

            if (!shouldUseBiometricsFromConfiguration)
                return false;

            return true;
        }

        private async Task<bool> CheckBiometrics()
        {
            this.BiometricsCancellationToken = new CancellationTokenSource();

            var authenticationRequest = new AuthenticationRequestConfiguration("Please use biometrics to prove your identity", "This is required for any charge.");
            var authenticationResult = await CrossFingerprint.Current.AuthenticateAsync(authenticationRequest, this.BiometricsCancellationToken.Token);

            return authenticationResult.Authenticated;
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

            transferInProgressViewController.CurrentTransferRequestKey = this.RequestKey;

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
                MainThread.BeginInvokeOnMainThread(() =>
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
                    ServicesProvider.MealRequestBasket.CompleteMealRequest();
                }
                else if (this.RequestType == Enums.PaymentType.WineRequest)
                {
                    message = iOSConstants.WineRequestPaymentSuccess;
                    ServicesProvider.WineRequestBasket.CompleteWineRequest();
                }

                if (string.IsNullOrEmpty(message))
                    return;

                if (!UIHelpers.IsViewControllerVisible(this))
                   return;

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    DisableChargeTheRoomButton();
                    DisableCreditCardButton();
                    this.ChargeTheRoomActivityIndicator.StopAnimating();

                    //TTGSnackbar messageSnackbar = new TTGSnackbar(message)
                    //{
                    //    Duration = TimeSpan.FromDays(360),//Timeout.InfiniteTimeSpan not working
                    //    BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                    //};
                    //messageSnackbar.ActionText = "OK";
                    //messageSnackbar.ActionTextColor = UIColor.White;
                    //messageSnackbar.ActionBlock = (snackBar) =>
                    //{
                    //    if (this.RequestType == Enums.PaymentType.MealRequest)
                    //    {
                    //        snackBar.Dismiss();
                    //        ServicesProvider.MealRequestBasket.ClearBasket();
                    //        ServicesProvider.MealRequestBasket.CompleteMealRequest();
                    //        (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);
                    //    }
                    //    else if (this.RequestType == Enums.PaymentType.WineRequest)
                    //    {
                    //        snackBar.Dismiss();
                    //        ServicesProvider.WineRequestBasket.ClearBasket();
                    //        ServicesProvider.WineRequestBasket.CompleteWineRequest();
                    //        (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);
                    //    }
                    //    else if (this.RequestType == Enums.PaymentType.TransferRequest)
                    //    {
                    //        if (this._scheduled)
                    //        {
                    //            snackBar.Dismiss();
                    //            (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);                                
                    //        }
                    //        else
                    //        {
                    //            GoToTransferInProgressViewController();
                    //        }
                    //    }
                    //};

                    //messageSnackbar.Show();
                });
            }
            else
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    EnableChargeTheRoomButton();
                    EnableCreditCardButton();
                    this.ChargeTheRoomActivityIndicator.StopAnimating();

                    //TTGSnackbar messageSnackbar = new TTGSnackbar(iOSConstants.GeneralErrorMessage)
                    //{
                    //    Duration = TimeSpan.FromSeconds(4),
                    //    BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                    //};

                    //messageSnackbar.ActionTextColor = UIColor.White;
                    //messageSnackbar.Show();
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
                        string databaseUrl = Utils.GetServiceRequestUrl<TransferRequest>();

                        this._firebaseGetItemQuery = this._firebaseGetItemQuery ??
                             ServicesProvider.FirebaseClient.Instance
                             .GetReferenceFromUrl(databaseUrl).GetQueryOrderedByKey().GetQueryEqualToValue(new NSString(this.RequestKey)).GetQueryLimitedToFirst(1);

                        this._firebaseGetItemQuery.ObserveSingleEvent(DataEventType.Value, (snapshot) =>
                        {
                            if (snapshot != null && snapshot.HasChildren)
                            {
                                TransferRequest transferRequest = TransferRequestModelsFactory.FromFirebaseObject(snapshot);
                                HandleTransferRequestItemResponse(transferRequest);
                            }
                        });
                        break;
                    }
                case nameof(MealRequest):
                    {
                        string databaseUrl = Utils.GetServiceRequestUrl<MealRequest>();
                        this._firebaseGetItemQuery = this._firebaseGetItemQuery ??
                             ServicesProvider.FirebaseClient.Instance
                             .GetReferenceFromUrl(databaseUrl).GetQueryOrderedByKey().GetQueryEqualToValue(new NSString(this.RequestKey)).GetQueryLimitedToFirst(1);

                        this._firebaseGetItemQuery.ObserveSingleEvent(DataEventType.Value, (snapshot) =>
                        {
                            if (snapshot != null && snapshot.HasChildren)
                            {
                                MealRequest mealRequest = MealRequestModelsFactory.FromFirebaseObject(snapshot);
                                HandleMealRequestItemResponse(mealRequest);
                            }
                        });

                        break;
                    }
                case nameof(WineRequest):
                    {
                        string databaseUrl = Utils.GetServiceRequestUrl<WineRequest>();
                        this._firebaseGetItemQuery = this._firebaseGetItemQuery ??
                             ServicesProvider.FirebaseClient.Instance
                             .GetReferenceFromUrl(databaseUrl).GetQueryOrderedByKey().GetQueryEqualToValue(new NSString(this.RequestKey)).GetQueryLimitedToFirst(1);

                        this._firebaseGetItemQuery.ObserveSingleEvent(DataEventType.Value, (snapshot) =>
                        {
                            if (snapshot != null && snapshot.HasChildren)
                            {
                                WineRequest wineRequest = WineRequestModelsFactory.FromFirebaseObject(snapshot);
                                HandleWineRequestItemResponse(wineRequest);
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

                Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(() =>
                {
                    //TTGSnackbar messageSnackbar = new TTGSnackbar("Request Charged")
                    //{
                    //    Duration = TimeSpan.FromDays(360),//Timeout.InfiniteTimeSpan,
                    //    BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                    //};
                    //messageSnackbar.ActionText = "OK";
                    //messageSnackbar.ActionTextColor = UIColor.White;
                    //messageSnackbar.ActionBlock = (snackBar) => { snackBar.Dismiss(); };

                    //messageSnackbar.Show();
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

                Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(() =>
                {
                    //TTGSnackbar messageSnackbar = new TTGSnackbar("Request Charged")
                    //{
                    //    Duration = TimeSpan.FromDays(360),//Timeout.InfiniteTimeSpan not working
                    //    BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                    //};
                    //messageSnackbar.ActionText = "OK";
                    //messageSnackbar.ActionTextColor = UIColor.White;
                    //messageSnackbar.ActionBlock = (snackBar) => { snackBar.Dismiss(); };

                    //messageSnackbar.Show();
                });
            }
            else
            {
                this.CreditCardButton.Enabled = true;
                this.ChargeTheRoomButton.Enabled = true;
                this.ChargeTheRoomActivityIndicator.StopAnimating();
            }
        }

        private void HandleWineRequestItemResponse(WineRequest wineRequest)
        {
            if (wineRequest.Status == Enums.WineRequestStatus.Paid)
            {
                this.CreditCardButton.Enabled = false;
                this.ChargeTheRoomButton.Enabled = false;
                this.ChargeTheRoomActivityIndicator.StopAnimating();

                Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(() =>
                {
                    //TTGSnackbar messageSnackbar = new TTGSnackbar("Request Charged")
                    //{
                    //    Duration = TimeSpan.FromDays(360),//Timeout.InfiniteTimeSpan not working
                    //    BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                    //};
                    //messageSnackbar.ActionText = "OK";
                    //messageSnackbar.ActionTextColor = UIColor.White;
                    //messageSnackbar.ActionBlock = (snackBar) => { snackBar.Dismiss(); };

                    //messageSnackbar.Show();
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

        protected override void Dispose(bool disposing)
        {
            //Analytics.TrackEvent($"Disposing {iOSUtils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")} :" + nameof(PaymentMethodSelectionViewController));            
            base.Dispose(disposing);
        }
    }
}