using CoreLocation;
using Hotel.iOS.Helpers;
using Microsoft.AppCenter.Crashes;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UIKit;
using Xamarin.Essentials;
using Framework.Common;
using Framework.Helpers;
using Hotel.iOS.Services;

namespace Hotel.iOS
{
    public partial class ServicesViewController : AbstractViewController
    {
        private bool _requestedLocationPermissions;
        private CancellationTokenSource _servicesCts;
        private ClickRegulator ClickButtonRequlator { get; set; }

        public ServicesViewController(IntPtr handle) : base(handle)
        {

        }

        public override void ViewDidLoad()
        {
            base.ViewDidLoad();
            Initialize();
        }

        private void Initialize()
        {
            var navigationBarHeight = this.NavigationController.NavigationBar.Frame.Size.Height;
            this.CenterScrollViewNSLayoutConstraint.Constant = -(navigationBarHeight/2);

            this.RoomServicesUIView.Layer.CornerRadius = 4;
            this.RoomServicesUIView.Layer.BorderColor = UIHelpers.GetCGColorFromRGB(27f, 49f, 71f);
            this.RoomServicesUIView.Layer.BorderWidth = 1.5f;

            this.HotelServicesUIView.Layer.CornerRadius = 4;
            this.HotelServicesUIView.Layer.BorderColor = UIHelpers.GetCGColorFromRGB(27f, 49f, 71f);
            this.HotelServicesUIView.Layer.BorderWidth = 1.5f;
        }

        public override void ViewWillAppear(bool animated)
        {
            base.ViewWillAppear(animated);

            this.NavigationController.NavigationBar.Hidden = true;

            BindSubscriptions();
            InitFlow();
        }

        public override void ViewWillDisappear(bool animated)
        {
            UIBarButtonItem backButton = new UIBarButtonItem($"Services", UIBarButtonItemStyle.Bordered, null, null);
            this.NavigationItem.BackBarButtonItem = backButton;

            base.ViewWillDisappear(animated);
        }

        public override void ViewDidDisappear(bool animated)
        {
            base.ViewDidDisappear(animated);
            DisposeSubscriptions();
        }

        public override void Activated()
        {
            BindSubscriptions();
            InitFlow();
            base.Activated();
        }

        public override void DeActivated()
        {
            DisposeSubscriptions();
            base.DeActivated();
        }

        public override void BindSubscriptions()
        {
            this.ClickButtonRequlator = new ClickRegulator();
            this.TransferRequestUIButton.TouchUpInside += TransferRequestUIButton_TouchUpInside;
            this.MealRequestUIButton.TouchUpInside += MealRequestUIButton_TouchUpInside;
            this.DoNotDisturbUIButton.TouchUpInside += DoNotDisturbUIButton_TouchUpInside;
            this.AmenitiesRequestUIButton.TouchUpInside += AmenitiesRequestUIButton_TouchUpInside;
            this.EarlyCheckInUIButton.TouchUpInside += EarlyCheckInUIButton_TouchUpInside;
            this.LateCheckOutUIButton.TouchUpInside += LateCheckOutUIButton_TouchUpInside;
            this.BreakfastInBedUIButton.TouchUpInside += BreakfastInBedUIButton_TouchUpInside;
            this.BaggageRequestUIButton.TouchUpInside += BaggageRequestUIButton_TouchUpInside;
            this.SunbedRequestUIButton.TouchUpInside += SunbedRequestUIButton_TouchUpInside;
            this.HotelShopUIBotton.TouchUpInside += HotelShopUIBotton_TouchUpInside;
            this.CoctailUIButton.TouchUpInside += CoctailUIButton_TouchUpInside;
            this.ACOnDemandUIButton.TouchUpInside += ACOnDemandUIButton_TouchUpInside;

            base.BindSubscriptions();
        }

        public void InitFlow()
        {
            if (_requestedLocationPermissions)
            {
                _requestedLocationPermissions = false;

                try
                {
                    MainThread.BeginInvokeOnMainThread(async () =>
                    {
                        var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();

                        if (status == PermissionStatus.Granted)
                        {
                            GoToTransferRequestViewController(requestedLocationPermissions: false);
                            return;
                        }
                        else
                        {                           
                            ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.DisabledLocationPermissions);
                        }
                    });
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);
                }
            }
        }

        private void ACOnDemandUIButton_TouchUpInside(object sender, EventArgs e)
        {
            if (this.ClickButtonRequlator.GetAndSet(nameof(ServicesViewController), preventOtherClicks: true))
                return;

            ServicesProvider.BreakfastRequestBasket.ClearBasket();
            GoToViewController(iOSEnums.Controllers.BreakfastRequestViewController);
        }

        private void CoctailUIButton_TouchUpInside(object sender, EventArgs e)
        {
            if (this.ClickButtonRequlator.GetAndSet(nameof(ServicesViewController), preventOtherClicks: true))
                return;

            ServicesProvider.WineRequestBasket.ClearBasket();
            GoToViewController(iOSEnums.Controllers.WineRequestViewController);
        }

        private void HotelShopUIBotton_TouchUpInside(object sender, EventArgs e)
        {
            if (this.ClickButtonRequlator.GetAndSet(nameof(ServicesViewController), preventOtherClicks: true))
                return;

            GoToViewController(iOSEnums.Controllers.HotelShopViewController);
        }

        private async void SunbedRequestUIButton_TouchUpInside(object sender, EventArgs e)
        {
            if (this.ClickButtonRequlator.GetAndSet(nameof(ServicesViewController), preventOtherClicks: true))
                return;

            //Once a user has granted (or denied) permissions by responding to the original permission request dialog,
            //the only way that the permissions can be changed is by the user themselves using the device settings app.
            await CheckLocationPermissions();
        }

        private void MealRequestUIButton_TouchUpInside(object sender, EventArgs e)
        {
            if (this.ClickButtonRequlator.GetAndSet(nameof(ServicesViewController), preventOtherClicks: true))
                return;

            ServicesProvider.MealRequestBasket.ClearBasket();
            ServicesProvider.MealRequestBasket.ResetMealMenu();

            GoToViewController(iOSEnums.Controllers.MealRequestViewController);
        }

        private void DoNotDisturbUIButton_TouchUpInside(object sender, EventArgs e)
        {
            if (this.ClickButtonRequlator.GetAndSet(nameof(ServicesViewController), preventOtherClicks: true))
                return;

            GoToViewController(iOSEnums.Controllers.DoNotDisturbViewController);
        }

        private void AmenitiesRequestUIButton_TouchUpInside(object sender, EventArgs e)
        {
            if (this.ClickButtonRequlator.GetAndSet(nameof(ServicesViewController), preventOtherClicks: true))
                return;

            GoToViewController(iOSEnums.Controllers.AmenitiesRequestViewController);
        }

        private void EarlyCheckInUIButton_TouchUpInside(object sender, EventArgs e)
        {
            if (this.ClickButtonRequlator.GetAndSet(nameof(ServicesViewController), preventOtherClicks: true))
                return;

            if (!((UIApplication.SharedApplication.Delegate as AppDelegate)?.Window?.RootViewController is MainController mainController))
                return;

            var servicesUiNavigationController = mainController.ViewControllers.ToList().FirstOrDefault(c => c.Title == iOSEnums.NavigationControllers.ServicesUINavigationController.ToString());
            var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.EarlyCheckInLateCheckOutViewController.ToString());
            if (targetViewController is EarlyCheckInLateCheckOutViewController earlyCheckInLateCheckOutViewController)
            {
                earlyCheckInLateCheckOutViewController.SelectedService = Enums.HotelServices.EarlyCheckIn;
                (servicesUiNavigationController as UINavigationController)?.PushViewController(targetViewController, true);
            }
        }

        private void LateCheckOutUIButton_TouchUpInside(object sender, EventArgs e)
        {
            if (this.ClickButtonRequlator.GetAndSet(nameof(ServicesViewController), preventOtherClicks: true))
                return;

            if (!((UIApplication.SharedApplication.Delegate as AppDelegate)?.Window?.RootViewController is MainController mainController))
                return;

            var servicesUiNavigationController = mainController.ViewControllers.ToList().FirstOrDefault(c => c.Title == iOSEnums.NavigationControllers.ServicesUINavigationController.ToString());
            var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.EarlyCheckInLateCheckOutViewController.ToString());
            if (targetViewController is EarlyCheckInLateCheckOutViewController earlyCheckInLateCheckOutViewController)
            {
                earlyCheckInLateCheckOutViewController.SelectedService = Enums.HotelServices.LateCheckOut;
                (servicesUiNavigationController as UINavigationController)?.PushViewController(targetViewController, true);
            }
        }

        private void BreakfastInBedUIButton_TouchUpInside(object sender, EventArgs e)
        {
            if (this.ClickButtonRequlator.GetAndSet(nameof(ServicesViewController), preventOtherClicks: true))
                return;

            ServicesProvider.BreakfastRequestBasket.ClearBasket();
            GoToViewController(iOSEnums.Controllers.AmenitiesRequestViewController);
        }

        private void BaggageRequestUIButton_TouchUpInside(object sender, EventArgs e)
        {
            if (this.ClickButtonRequlator.GetAndSet(nameof(ServicesViewController), preventOtherClicks: true))
                return;

            GoToViewController(iOSEnums.Controllers.BaggageRequestViewController);
        }

        private async void TransferRequestUIButton_TouchUpInside(object sender, EventArgs e)
        {
            if (this.ClickButtonRequlator.GetAndSet(nameof(ServicesViewController), preventOtherClicks: true))
                return;

            //Once a user has granted (or denied) permissions by responding to the original permission request dialog,
            //the only way that the permissions can be changed is by the user themselves using the device settings app.
            await CheckLocationPermissions();
        }

        public override void DisposeSubscriptions()
        {
            this.TransferRequestUIButton.TouchUpInside -= TransferRequestUIButton_TouchUpInside;
            this.BaggageRequestUIButton.TouchUpInside -= BaggageRequestUIButton_TouchUpInside;
            this.BreakfastInBedUIButton.TouchUpInside -= BreakfastInBedUIButton_TouchUpInside;
            this.LateCheckOutUIButton.TouchUpInside -= LateCheckOutUIButton_TouchUpInside;
            this.EarlyCheckInUIButton.TouchUpInside -= EarlyCheckInUIButton_TouchUpInside;
            this.AmenitiesRequestUIButton.TouchUpInside -= AmenitiesRequestUIButton_TouchUpInside;
            this.DoNotDisturbUIButton.TouchUpInside -= DoNotDisturbUIButton_TouchUpInside;
            this.MealRequestUIButton.TouchUpInside -= MealRequestUIButton_TouchUpInside;
            this.SunbedRequestUIButton.TouchUpInside -= SunbedRequestUIButton_TouchUpInside;
            this.HotelShopUIBotton.TouchUpInside -= HotelShopUIBotton_TouchUpInside;
            this.CoctailUIButton.TouchUpInside -= CoctailUIButton_TouchUpInside;
            this.ACOnDemandUIButton.TouchUpInside -= ACOnDemandUIButton_TouchUpInside;

            this.ClickButtonRequlator?.Dispose();
            this.ClickButtonRequlator = null;
            this._servicesCts?.Cancel(true);
            this._servicesCts?.Dispose();
            this._servicesCts = null;

            base.DisposeSubscriptions();
        }      

        private void GoToTransferRequestViewController(bool requestedLocationPermissions)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                if (!((UIApplication.SharedApplication.Delegate as AppDelegate)?.Window?.RootViewController is MainController mainController))
                    return;

                var servicesUiNavigationController = mainController.ViewControllers.ToList().FirstOrDefault(controller => controller.Title == iOSEnums.NavigationControllers.ServicesUINavigationController.ToString());
                var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.TransferRequestViewController.ToString());

                (targetViewController as TransferRequestViewController).RequestedLocationPermissions = requestedLocationPermissions;

                (servicesUiNavigationController as UINavigationController)?.PushViewController(targetViewController, true);

            });
        }

        private void GoToViewController(iOSEnums.Controllers controller)
        {
            if (!((UIApplication.SharedApplication.Delegate as AppDelegate)?.Window?.RootViewController is MainController mainController))
                return;

            var servicesUiNavigationController = mainController.ViewControllers.ToList().FirstOrDefault(c => c.Title == iOSEnums.NavigationControllers.ServicesUINavigationController.ToString());
            var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(controller.ToString());
            (servicesUiNavigationController as UINavigationController)?.PushViewController(targetViewController, true);
        }

        private async Task CheckLocationPermissions()
        {
            _servicesCts?.Cancel();
            _servicesCts = new CancellationTokenSource();

            try
            {
                var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();

                if (status == PermissionStatus.Granted)
                {
                    GoToTransferRequestViewController(requestedLocationPermissions: false);
                    return;
                }
                else if (status == PermissionStatus.Unknown)
                {
                    _requestedLocationPermissions = true;
                    var geolocationRequest = new GeolocationRequest(GeolocationAccuracy.Best, TimeSpan.FromMinutes(Constants.GetLocationTimeoutMinutes));
                    var currentLocation = await Geolocation.GetLocationAsync(geolocationRequest, this._servicesCts.Token);
                    return;
                }
                else if (status == PermissionStatus.Denied || status == PermissionStatus.Disabled || status == PermissionStatus.Restricted)
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.DisabledLocationPermissions);
                    });
                    return;
                }
                else
                {
                    return;
                }
            }
            catch (FeatureNotSupportedException)
            {
                // Handle not supported on device exception
                return;
            }
            catch (FeatureNotEnabledException)
            {
                // Handle not enabled on device exception
                return;
            }
            catch (PermissionException)
            {
                // Handle permission exception
                return;
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
                Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(() =>
                {
                    ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.DisabledLocationPermissions);
                });

                return;
            }
        }
    }
}