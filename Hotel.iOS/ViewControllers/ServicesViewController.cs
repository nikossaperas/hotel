using CoreLocation;
using Hotel.iOS.Helpers;
using Microsoft.AppCenter.Crashes;
using System;
using System.Linq;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using System.Threading.Tasks;
using UIKit;
using Xamarin.Essentials;
using Framework.Common;

namespace Hotel.iOS
{
    public partial class ServicesViewController : AbstractViewController
    {
        private IDisposable _goToTransferRequestClickObservable;
        private IDisposable _goToMealRequestClickObservable;
        private IDisposable _goToDoNotDisturbClickObservable;
        private IDisposable _goToEarlyCheckInClickObservable;
        private IDisposable _goToLateCheckOutClickObservable;
                
        private IDisposable _goToAmenitiesRequestClickObservable;
        private IDisposable _goToBreakfastRequestClickObservable;
        private IDisposable _goToCoctailInBedClickObservable;
        private IDisposable _goToACOnDemandClickObservable;
        private IDisposable _goToSunbedRequestClickObservable;
        private IDisposable _goToHotelShopClickObservable;
        private IDisposable _goToBaggageRequestClickObservable;

        private bool _requestedLocationPermissions;
        private CancellationTokenSource _servicesCts;
        private CLLocationManager _CCLocationManager;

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
            base.Activated();
        }

        public override void DeActivated()
        {
            DisposeSubscriptions();
            base.DeActivated();
        }

        public override void BindSubscriptions()
        {
            this._goToTransferRequestClickObservable = this._goToTransferRequestClickObservable ?? Observable.FromEventPattern(
                   handler => this.TransferRequestUIButton.TouchUpInside += handler,
                   handler => this.TransferRequestUIButton.TouchUpInside -= handler)
               .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
               .SelectMany(x => x.Take(1))
               .Select(x => Observable.FromAsync(async () =>
               {
                   //Once a user has granted (or denied) permissions by responding to the original permission request dialog,
                   //the only way that the permissions can be changed is by the user themselves using the device settings app.
                   await CheckLocationPermissions();
               }))
               .Concat()
               .SubscribeOn(TaskPoolScheduler.Default)
               .ObserveOn(SynchronizationContext.Current)
               .Subscribe();

            this._goToMealRequestClickObservable = this._goToMealRequestClickObservable ?? Observable.FromEventPattern(
                   handler => this.MealRequestUIButton.TouchUpInside += handler,
                   handler => this.MealRequestUIButton.TouchUpInside -= handler)
               .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
               .SelectMany(x => x.Take(1))
               .SubscribeOn(TaskPoolScheduler.Default)
               .ObserveOn(SynchronizationContext.Current)
               .Subscribe(onNext: (obj) =>
               {
                   ServicesProvider.MealRequestBasket.ClearBasket();
                   GoToViewController(iOSEnums.Controllers.MealRequestViewController);
               });


            this._goToDoNotDisturbClickObservable = this._goToDoNotDisturbClickObservable ?? Observable.FromEventPattern(
                 handler => this.DoNotDisturbUIButton.TouchUpInside += handler,
                 handler => this.DoNotDisturbUIButton.TouchUpInside -= handler)
             .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
             .SelectMany(x => x.Take(1))
             .SubscribeOn(TaskPoolScheduler.Default)
             .ObserveOn(SynchronizationContext.Current)
             .Subscribe(onNext: (obj) =>
             {
                 GoToViewController(iOSEnums.Controllers.DoNotDisturbViewController);
             });

            this._goToAmenitiesRequestClickObservable = this._goToAmenitiesRequestClickObservable ?? Observable.FromEventPattern(
                handler => this.AmenitiesRequestUIButton.TouchUpInside += handler,
                handler => this.AmenitiesRequestUIButton.TouchUpInside -= handler)
            .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
            .SelectMany(x => x.Take(1))
            .SubscribeOn(TaskPoolScheduler.Default)
            .ObserveOn(SynchronizationContext.Current)
            .Subscribe(onNext: (obj) =>
            {
                GoToViewController(iOSEnums.Controllers.AmenitiesRequestViewController);
            });

            this._goToEarlyCheckInClickObservable = this._goToEarlyCheckInClickObservable ?? Observable.FromEventPattern(
               handler => this.EarlyCheckInUIButton.TouchUpInside += handler,
               handler => this.EarlyCheckInUIButton.TouchUpInside -= handler)
           .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
           .SelectMany(x => x.Take(1))
           .SubscribeOn(TaskPoolScheduler.Default)
           .ObserveOn(SynchronizationContext.Current)
           .Subscribe(onNext: (obj) =>
           {

               if (!((UIApplication.SharedApplication.Delegate as AppDelegate)?.Window?.RootViewController is MainController mainController))
                   return;

               var servicesUiNavigationController = mainController.ViewControllers.ToList().FirstOrDefault(c => c.Title == iOSEnums.NavigationControllers.ServicesUINavigationController.ToString());
               var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.EarlyCheckInLateCheckOutViewController.ToString());
               if (targetViewController is EarlyCheckInLateCheckOutViewController earlyCheckInLateCheckOutViewController)
               {
                   earlyCheckInLateCheckOutViewController.SelectedService = Enums.HotelServices.EarlyCheckIn;
                   (servicesUiNavigationController as UINavigationController)?.PushViewController(targetViewController, true);
               }
           });


            this._goToLateCheckOutClickObservable = this._goToLateCheckOutClickObservable ?? Observable.FromEventPattern(
               handler => this.LateCheckOutUIButton.TouchUpInside += handler,
               handler => this.LateCheckOutUIButton.TouchUpInside -= handler)
           .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
           .SelectMany(x => x.Take(1))
           .SubscribeOn(TaskPoolScheduler.Default)
           .ObserveOn(SynchronizationContext.Current)
           .Subscribe(onNext: (obj) =>
           {

               if (!((UIApplication.SharedApplication.Delegate as AppDelegate)?.Window?.RootViewController is MainController mainController))
                   return;

               var servicesUiNavigationController = mainController.ViewControllers.ToList().FirstOrDefault(c => c.Title == iOSEnums.NavigationControllers.ServicesUINavigationController.ToString());
               var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.EarlyCheckInLateCheckOutViewController.ToString());
               if (targetViewController is EarlyCheckInLateCheckOutViewController earlyCheckInLateCheckOutViewController)
               {
                   earlyCheckInLateCheckOutViewController.SelectedService = Enums.HotelServices.LateCheckOut;
                   (servicesUiNavigationController as UINavigationController)?.PushViewController(targetViewController, true);
               }
           });


            this._goToBreakfastRequestClickObservable = this._goToBreakfastRequestClickObservable ?? Observable.FromEventPattern(
               handler => this.BreakfastInBedUIButton.TouchUpInside += handler,
               handler => this.BreakfastInBedUIButton.TouchUpInside -= handler)
           .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
           .SelectMany(x => x.Take(1))
           .SubscribeOn(TaskPoolScheduler.Default)
           .ObserveOn(SynchronizationContext.Current)
           .Subscribe(onNext: (obj) =>
           {
               ServicesProvider.BreakfastRequestBasket.ClearBasket();
               GoToViewController(iOSEnums.Controllers.BreakfastRequestViewController);
           });

            this._goToCoctailInBedClickObservable = this._goToCoctailInBedClickObservable ?? Observable.FromEventPattern(
              handler => this.CoctailUIButton.TouchUpInside += handler,
              handler => this.CoctailUIButton.TouchUpInside -= handler)
          .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
          .SelectMany(x => x.Take(1))
          .SubscribeOn(TaskPoolScheduler.Default)
          .ObserveOn(SynchronizationContext.Current)
          .Subscribe(onNext: (obj) =>
          {
              //GoToViewController(iOSEnums.Controllers.BreakfastInBedViewController);
          });

            this._goToACOnDemandClickObservable = this._goToACOnDemandClickObservable ?? Observable.FromEventPattern(
            handler => this.ACOnDemandUIButton.TouchUpInside += handler,
            handler => this.ACOnDemandUIButton.TouchUpInside -= handler)
        .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
        .SelectMany(x => x.Take(1))
        .SubscribeOn(TaskPoolScheduler.Default)
        .ObserveOn(SynchronizationContext.Current)
        .Subscribe(onNext: (obj) =>
        {
            //GoToViewController(iOSEnums.Controllers.BreakfastInBedViewController);
        });


        this._goToSunbedRequestClickObservable = this._goToSunbedRequestClickObservable ?? Observable.FromEventPattern(
              handler => this.SunbedRequestUIButton.TouchUpInside += handler,
              handler => this.SunbedRequestUIButton.TouchUpInside -= handler)
           .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
           .SelectMany(x => x.Take(1))
           .SubscribeOn(TaskPoolScheduler.Default)
           .ObserveOn(SynchronizationContext.Current)
           .Subscribe(onNext: (obj) =>
           {
               //GoToViewController(iOSEnums.Controllers.BreakfastInBedViewController);
         });

            this._goToHotelShopClickObservable = this._goToHotelShopClickObservable ?? Observable.FromEventPattern(
                          handler => this.HotelShopUIBotton.TouchUpInside += handler,
                          handler => this.HotelShopUIBotton.TouchUpInside -= handler)
                       .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
                       .SelectMany(x => x.Take(1))
                       .SubscribeOn(TaskPoolScheduler.Default)
                       .ObserveOn(SynchronizationContext.Current)
                       .Subscribe(onNext: (obj) =>
                       {
                           //GoToViewController(iOSEnums.Controllers.BreakfastInBedViewController);
                       });

            this._goToBaggageRequestClickObservable = this._goToBaggageRequestClickObservable ?? Observable.FromEventPattern(
                          handler => this.BaggageRequestUIButton.TouchUpInside += handler,
                          handler => this.BaggageRequestUIButton.TouchUpInside -= handler)
                       .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
                       .SelectMany(x => x.Take(1))
                       .SubscribeOn(TaskPoolScheduler.Default)
                       .ObserveOn(SynchronizationContext.Current)
                       .Subscribe(onNext: (obj) =>
                       {
                           GoToViewController(iOSEnums.Controllers.BaggageRequestViewController);
                       });

            if (_CCLocationManager == null)
            {
                _CCLocationManager = new CLLocationManager();
                _CCLocationManager.AuthorizationChanged += CCLocationManagerAuthorizationChanged;
            }

            base.BindSubscriptions();
        }

        public override void DisposeSubscriptions()
        {
            this._goToMealRequestClickObservable?.Dispose();
            this._goToMealRequestClickObservable = null;
            this._goToTransferRequestClickObservable?.Dispose();
            this._goToTransferRequestClickObservable = null;
            this._goToDoNotDisturbClickObservable?.Dispose();
            this._goToDoNotDisturbClickObservable = null;
            this._goToAmenitiesRequestClickObservable?.Dispose();
            this._goToAmenitiesRequestClickObservable = null;
            this._goToEarlyCheckInClickObservable?.Dispose();
            this._goToEarlyCheckInClickObservable = null;
            this._goToLateCheckOutClickObservable?.Dispose();
            this._goToLateCheckOutClickObservable = null;

            this._goToBreakfastRequestClickObservable?.Dispose();
            this._goToBreakfastRequestClickObservable = null;
            this._goToCoctailInBedClickObservable?.Dispose();
            this._goToCoctailInBedClickObservable = null;
            this._goToACOnDemandClickObservable?.Dispose();
            this._goToACOnDemandClickObservable = null;
            this._goToSunbedRequestClickObservable?.Dispose();
            this._goToSunbedRequestClickObservable = null;
            this._goToHotelShopClickObservable?.Dispose();
            this._goToHotelShopClickObservable = null;
            this._goToBaggageRequestClickObservable?.Dispose();
            this._goToBaggageRequestClickObservable = null;

            this._servicesCts?.Cancel();
            this._servicesCts?.Dispose();
            this._servicesCts = null;

            if (!_requestedLocationPermissions)
            {
                if (_CCLocationManager != null)
                {
                    _CCLocationManager.AuthorizationChanged -= CCLocationManagerAuthorizationChanged;
                    _CCLocationManager = null;
                }
            }

            base.DisposeSubscriptions();
        }

        private void CCLocationManagerAuthorizationChanged(object obj1, CLAuthorizationChangedEventArgs e)
        {
            Task.Run(async () =>
            {

                var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();

                if (_requestedLocationPermissions)
                {
                    _requestedLocationPermissions = false;
                    if (status == PermissionStatus.Granted)
                    {
                        GoToTransferRequestViewController(requestedLocationPermissions: true);
                    }
                    else
                    {
                        InvokeOnMainThread(() =>
                        {
                            BindSubscriptions();
                            ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.DisabledLocationPermissions);
                        });
                    }
                }
            });
        }

        private void GoToTransferRequestViewController(bool requestedLocationPermissions)
        {
            InvokeOnMainThread(() =>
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
                    InvokeOnMainThread(() =>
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
                InvokeOnMainThread(() =>
                {
                    ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.DisabledLocationPermissions);
                });

                return;
            }
        }
    }
}