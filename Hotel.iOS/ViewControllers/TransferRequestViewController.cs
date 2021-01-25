using Foundation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using CoreGraphics;
using CoreLocation;
using Hotel.iOS.Helpers;
using MapKit;
using Microsoft.AppCenter.Crashes;
using ObjCRuntime;
using UIKit;
using Xamarin.Essentials;
using System.Reactive.Linq;
using System.Reactive.Concurrency;
using System.Reactive.Subjects;
using Airbnb.Lottie;
using Firebase.Database;
using Hotel.iOS.Models;
using Hotel.iOS.Interfaces;
using Framework.Common;
using Framework.Models;
using Hotel.iOS.Factories;
using Framework.Helpers;
using Microsoft.AppCenter.Analytics;

namespace Hotel.iOS
{
    public partial class TransferRequestViewController : AbstractViewController
    {
        private Enums.TransferRequestMode CurrentMode = Enums.TransferRequestMode.PickUp;

        private Location PickUpLocation { get; set; }
        private Location DestinationLocation { get; set; }
        private string PickUpAddress { get; set; }
        private string DestinationAddress { get; set; }
        private MKMapView MapView { get; set; }
        private CancellationTokenSource GetCurrentLocationCts { get; set; }
        private CancellationTokenSource GetRouteCts { get; set; }
        private CancellationTokenSource GetAddressCts { get; set; }
        private MKPointAnnotation PickUpAnnotation { get; set; }
        private MKPointAnnotation DestinationAnnotation { get; set; }
        private string TransferRequestCost { get; set; }
        private CustomAlertViewController TransferRequestDialog { get; set; }

        private int TransferRequestNoDriverResponseEllapsedTime = default(int);
        private TransferRequest TransferRequest { get; set; }
        private MKPolyline Polyline { get; set; }
        private DatabaseReference FirebaseStatusDatabaseReference { get; set; }
        private DatabaseQuery FirebaseCheckForInProgressTransferRequestsQuery { get; set; }
        private Subject<TransferRequest> TransferRequestSubject { get; set; }
        private IObservable<TransferRequest> TransferRequestObservable { get; set; }
        private IDisposable TransferRequestSubscription { get; set; }
        private LOTAnimationView MapLoadingAnimation { get; set; }
        private IDisposable BackClickObservable { get; set; }
        private string TransferRequestInProgressKey { get; set; }

        public bool RequestedLocationPermissions { get; set; }

        public TransferRequestViewController(IntPtr handle) : base(handle)
        {
        }

        public override void ViewDidLoad()
        {
            base.ViewDidLoad();
            Initialize();
        }

        public override void ViewWillAppear(bool animated)
        {
            base.ViewWillAppear(animated);

            this.NavigationController.NavigationBar.Hidden = false;
            this.Title = "Transfer Request";

            if (CheckLocationPermissions(CLLocationManager.Status))
            {
                InitializeTransferRequestFlow();
            }
            else
            {
                //Request location permissions anf if granted  call InitializeTransferRequestFlow();
                this.View.Hidden = true;

                var locationManager = new CLLocationManager();
                locationManager.RequestWhenInUseAuthorization();
                locationManager.AuthorizationChanged += async (o, eventArgs) =>
                {

                    var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();

                    if (status == PermissionStatus.Granted)
                    {
                        this.View.Hidden = false;
                        InitializeTransferRequestFlow();
                    }
                    else
                    {
                        (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);
                        return;
                    }
                };
            }

            BindSubscriptions();
        }

        private void InitializeTransferRequestFlow()
        {
            ClearMap();

            //Hide the CheckBoxes
            this.TransferRequestCheckBoxesUITableView.Hidden = true;

            InitializeMap(new Location { Latitude = Framework.Common.Constants.HotelLatitude, Longitude = Framework.Common.Constants.HotelLongitude });

            Task.Run(async () =>
            {

                this.PickUpLocation = await GetCurrentLocation();

                if (this.PickUpLocation == null)
                {
                    if (UIHelpers.GetCurrentViewController() is TransferRequestViewController)
                    {
                        ServicesProvider.AlertProvider.Show(iOSConstants.UnableToGetCurrentLocation);
                    }
                    return;
                }

                this.PickUpAddress = await GetAddress(this.PickUpLocation);

                InvokeOnMainThread(() =>
                {
                    DisableButton();

                    InitializeMap(this.PickUpLocation);

                    SetPickUpLocationUI(true);

                    if (ServicesProvider.FirebaseClient.Instance == null)
                    {
                        ServicesProvider.AlertProvider.Show(iOSConstants.GeneralErrorMessage);
                    }
                    else
                    {
                        if (ServicesProvider.FirebaseClient.User == null)
                        {
                            //Do nothing
                        }
                        else
                        {
                            //EnableProgressBar();
                            //DisableButton();
                            //CheckForInProgressTransferRequests();
                            DisableProgressBar();
                            EnableButton();
                        }
                    }

                });
            });
        }

        private void ClearMap()
        {
            MapView?.RemoveAnnotations();
            MapView?.RemoveOverlays();
        }

        public override void ViewWillDisappear(bool animated)
        {
            CancelTransferServiceRequest();
            DisposeSubscriptions();
            base.ViewWillDisappear(animated);            
        }

        public override void BindSubscriptions()
        {
            this.BackClickObservable = Observable.FromEventPattern(
                    handler => this.BackButton.TouchUpInside += handler,
                    handler => this.BackButton.TouchUpInside -= handler)
                .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Framework.Common.Constants.ThrottleMillisecondsSecondsDuration)))
                .SelectMany(x => x.Take(1))
                .Select(x => Observable.FromAsync(async () =>
                {
                    await BackButtonClick();
                }))
                .Concat()
                .SubscribeOn(TaskPoolScheduler.Default)
                .ObserveOn(SynchronizationContext.Current)
                .Subscribe();

            base.BindSubscriptions();
        }

        public override void DisposeSubscriptions()
        {
            this.MapView?.Dispose();

            this.GetCurrentLocationCts?.Cancel();
            this.GetCurrentLocationCts?.Dispose();
            this.GetCurrentLocationCts = null;

            this.GetRouteCts?.Cancel();
            this.GetRouteCts?.Dispose();
            this.GetRouteCts = null;

            this.GetAddressCts?.Cancel();
            this.GetAddressCts?.Dispose();
            this.GetAddressCts = null;

            this.BackClickObservable?.Dispose();
            this.BackClickObservable = null;

            ServicesProvider.AlertProvider.Dismiss();

            this.TransferRequestInProgressKey = null;

            this.TransferRequestDialog?.DismissViewController(false, null);

            DisposeFirebaseSubscriptions();

            DisposeTransferRequestSubscriptions();

            CancelTransferRequestOnBackground();

            base.DisposeSubscriptions();
        }

        private void CancelTransferServiceRequest()
        {
            if (this.TransferRequest != null && this.TransferRequest.Key != null && this.TransferRequest.Status == Enums.TransferRequestStatus.Received)
            {
                UpdateTransferRequestStatus(Enums.TransferRequestStatus.UserCanceled);
            }
        }

        private void UpdateTransferRequestStatus(Enums.TransferRequestStatus newStatus)
        {
            ServicesProvider.FirebaseClient.User.GetIdToken(new Firebase.Auth.AuthTokenHandler((token, error) => {

                Task.Run(async () =>
                {
                    var firebaseUserToken = token;
                    var serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");

                    var headers = new Dictionary<string, string>();
                    headers.Add("ServerAPIToken", serverAPIToken);
                    headers.Add("FirebaseUserToken", firebaseUserToken);

                    string updateTransferRequestStatusURL = Urls.GetTransferRequestStatusUpdateUrl(this.TransferRequest.Key, ((int)newStatus).ToString(), "NaN");

                    await Helpers.iOSUtils.GetJson(updateTransferRequestStatusURL, CancellationToken.None, headers);
                });


            }));
        }

        private void CancelTransferRequestOnBackground()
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

                    string updateMealRequestStatusURL = Urls.GetTransferRequestStatusUpdateUrl(this.TransferRequest.Key, ((int)Enums.TransferRequestStatus.UserCanceled).ToString(), "NaN");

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
            Analytics.TrackEvent("Canceling Transfer Service Request on background expired");
        }

        private void DisposeFirebaseSubscriptions()
        {
            this.FirebaseStatusDatabaseReference?.RemoveAllObservers();
            this.FirebaseStatusDatabaseReference = null;

            this.FirebaseCheckForInProgressTransferRequestsQuery?.RemoveAllObservers();
            this.FirebaseCheckForInProgressTransferRequestsQuery = null;
        }

        public void DisposeTransferRequestSubscriptions()
        {
            this.TransferRequestSubject?.Dispose();
            this.TransferRequestSubject = null;

            this.TransferRequestObservable = null;

            this.TransferRequestSubscription?.Dispose();
            this.TransferRequestSubscription = null;
        }

        public override void Activated()
        {
            if (this.RequestedLocationPermissions)
            {
                this.RequestedLocationPermissions = false;
                return;
            }

            InitializeTransferRequestFlow();

            BindSubscriptions();

            base.Activated();
        }

        public override void DeActivated()
        {
            CancelTransferRequestOnBackground();
            DisposeSubscriptions();
            base.DeActivated();
        }

        public async Task BackButtonClick()
        {
            if (!IsOperationInProgress())
            {
                var pickUpRect = this.TransferRequestUICollectionView.GetLayoutAttributesForItem(NSIndexPath.FromItemSection((int)Enums.TransferRequestMode.PickUp, 0)).Frame;
                this.TransferRequestUICollectionView.ScrollRectToVisible(pickUpRect, false);
                InitializeTransferRequestFlow();
            }
            await Task.CompletedTask;
        }

        private async Task<Location> GetCurrentLocation()
        {
            Location currentLocation = null;

            try
            {
                this.GetCurrentLocationCts?.Cancel();

                this.GetCurrentLocationCts = new CancellationTokenSource();

                var geolocationRequest = new GeolocationRequest(GeolocationAccuracy.Best, TimeSpan.FromMinutes(Framework.Common.Constants.GetLocationTimeoutMinutes));
                currentLocation = await Geolocation.GetLocationAsync(geolocationRequest, this.GetCurrentLocationCts.Token);
            }
            catch (FeatureNotSupportedException)
            {
                // Handle not supported on device exception				
            }
            catch (FeatureNotEnabledException)
            {
                // Handle not enabled on device exception				
            }
            catch (PermissionException)
            {
                // Handle permission exception				
            }
            catch (OperationCanceledException)
            {
                // Handle operation canceled exception				
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }

            return currentLocation;
        }

        private void InitializeMap(Location location)
        {
            var existingMapView = this.MapViewWrapper.Subviews.FirstOrDefault(v => v is MKMapView) as MKMapView;

            if (existingMapView != null)
            {
                existingMapView.RemoveAnnotations();
                existingMapView.Delegate = null;
            }

            MapView = existingMapView ?? new MKMapView(new CGRect(0, 0, UIScreen.MainScreen.Bounds.Width, this.View.Bounds.Height - 170 - 48));

            MapView.SetRegion(new MKCoordinateRegion(new CLLocationCoordinate2D { Latitude = location.Latitude, Longitude = location.Longitude }, new MKCoordinateSpan(0.1, 0.1)), animated: false);

            MapView.MapType = MKMapType.Standard;
            MapView.ZoomEnabled = true;
            MapView.ScrollEnabled = true;
            MapView.ShowsUserLocation = false;

            if (existingMapView != null)
            {
                MapView.SetNeedsDisplay();
            }
            else
            {
                this.MapViewWrapper.AddSubview(MapView);
            }

            if (!(MapView.Delegate is TransferRequestMapViewDelegate))
            {
                MapView.Delegate = new TransferRequestMapViewDelegate(this);
            }
        }

        private async Task<string> GetAddress(Location location)
        {
            if (location == null)
                return null;

            string evaluatedAddress = "Unknown address";
            try
            {
                this.GetAddressCts?.Cancel();

                this.GetAddressCts = new CancellationTokenSource();

                IEnumerable<Placemark> addresses = null;
                await Task.Run(async () =>
                {
                    addresses = await Geocoding.GetPlacemarksAsync(location.Latitude, location.Longitude);
                }, this.GetAddressCts.Token);

                var mostProbableAddress = addresses?.ToList()?.FirstOrDefault();
                if (mostProbableAddress != null)
                {
                    var firstPart = mostProbableAddress.Thoroughfare == mostProbableAddress.FeatureName ?
                        mostProbableAddress.Thoroughfare
                        : $"{mostProbableAddress.Thoroughfare} {mostProbableAddress.FeatureName}";

                    var secondPart = !string.IsNullOrWhiteSpace(mostProbableAddress.Locality) ? mostProbableAddress.Locality : "Unknown address";

                    evaluatedAddress = $"{firstPart} - {secondPart}";
                }
            }
            catch (Exception ex) when (ex is OperationCanceledException)
            {
                return null;
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }

            return evaluatedAddress;
        }

        private void Initialize()
        {
            this.Title = iOSConstants.TransferRequest;

            this.TransferRequestUICollectionView.RegisterClassForCell(typeof(PickUpCollectionViewCell), new NSString("PickUpCellId"));
            this.TransferRequestUICollectionView.RegisterClassForCell(typeof(DestinationCollectionViewCell), new NSString("DestinationCellId"));
            this.TransferRequestUICollectionView.RegisterClassForCell(typeof(RequestTransferCollectionViewCell), new NSString("RequestTransferCellId"));
            this.TransferRequestUICollectionView.DataSource = new TransferRequestCollectionViewDataSource(
                new List<Enums.TransferRequestMode>
                {
                    Enums.TransferRequestMode.PickUp,
                    Enums.TransferRequestMode.Destination,
                    Enums.TransferRequestMode.RequestTransfer
                },
                new CollectionViewButtonClickListener(this));

            this.TransferRequestUICollectionView.CollectionViewLayout = new TransferRequestCollectionViewLayout();
            this.TransferRequestUICollectionView.CollectionViewLayout.RegisterClassForDecorationView(typeof(TransferRequestDecorationView), new NSString("TransferRequestDecorationView"));
            this.TransferRequestUICollectionView.Delegate = new TransferRequestCollectionViewDelegate(this);
            this.TransferRequestUICollectionView.PagingEnabled = true;
            this.TransferRequestUICollectionView.ClipsToBounds = true;
            this.TransferRequestUICollectionView.ScrollEnabled = false;

            this.TransferRequestCheckBoxesUITableView.Source = new CheckBoxesTableViewSource(this);

            this.MapLoadingAnimation = LOTAnimationView.AnimationNamed("map_loading");
            this.MapLoadingAnimation.ContentMode = UIViewContentMode.ScaleAspectFill;
            this.MapLoadingAnimation.LoopAnimation = true;
            this.MapLoadingAnimation.Frame = new CGRect(0, 0, this.MapLoadingWrapperUIView.Frame.Width, this.MapLoadingWrapperUIView.Frame.Height);
            this.MapLoadingWrapperUIView.AddSubview(this.MapLoadingAnimation);
            this.MapLoadingWrapperUIView.Hidden = true;
        }

        public void OnButtonClicked()
        {
            if (this.CurrentMode == Enums.TransferRequestMode.PickUp)
            {
                if (this.PickUpLocation != null)
                {
                    var destinationRect = this.TransferRequestUICollectionView.GetLayoutAttributesForItem(NSIndexPath.FromItemSection((int)Enums.TransferRequestMode.Destination, 0)).Frame;
                    this.TransferRequestUICollectionView.ScrollRectToVisible(destinationRect, true);
                    //Not working on iOS 14
                    //this.TransferRequestUICollectionView.ScrollToItem(NSIndexPath.FromItemSection((int)Enums.TransferRequestMode.Destination, 0), UICollectionViewScrollPosition.CenteredHorizontally, true);
                }
            }
            else if (this.CurrentMode == Enums.TransferRequestMode.Destination)
            {
                if (this.PickUpLocation != null && this.DestinationLocation != null)
                {
                    var requestTransferRect = this.TransferRequestUICollectionView.GetLayoutAttributesForItem(NSIndexPath.FromItemSection((int)Enums.TransferRequestMode.RequestTransfer, 0)).Frame;
                    this.TransferRequestUICollectionView.ScrollRectToVisible(requestTransferRect, true);
                }
            }
            else if (this.CurrentMode == Enums.TransferRequestMode.RequestTransfer)
            {
                _ = Task.Run(async () =>
                {
                    if (!(await Common.ValidReservation()))
                    {
                        InvokeOnMainThread(() =>
                        {
                            ServicesProvider.AlertProvider.Show(iOSConstants.PleaseVerifyYourReservationFirst);
                        });
                    }
                    else if ((await Common.HasReservationExpired()))
                    {
                        InvokeOnMainThread(() =>
                        {
                            ServicesProvider.AlertProvider.Show(iOSConstants.PassedServicesDates);
                        });
                    }
                    else
                    {
                        if (int.Parse(this.TransferRequestCost) <= 0)
                        {
                            return;
                        }

                        if (ServicesProvider.FirebaseClient.User == null)
                        {
                            await ServicesProvider.FirebaseClient.Authorize();

                            if (!UIHelpers.IsViewConstrollerVisible(this))
                                return;

                            if (ServicesProvider.FirebaseClient.User == null)
                            {
                                InvokeOnMainThread(() =>
                                {
                                    ServicesProvider.AlertProvider.Show(iOSConstants.GeneralErrorMessage);
                                });
                            }
                            else
                            {
                                InvokeOnMainThread(() =>
                                {
                                    DisableButton();
                                    EnableProgressBar();
                                    RequestTransfer();
                                });
                            }
                        }
                        else
                        {
                            InvokeOnMainThread(() =>
                            {
                                DisableButton();
                                EnableProgressBar();
                                RequestTransfer();
                            });
                        }
                    }
                });
            }
        }

        public bool IsOperationInProgress()
        {
            return GetCurrentCollectionViewCell()?.IsOperationInProgress() ?? true;
        }

        private void DisableProgressBar()
        {
            GetCurrentCollectionViewCell()?.DisableProgressBar();
        }

        private void EnableProgressBar()
        {
            GetCurrentCollectionViewCell()?.EnableProgressBar();
        }

        private void DisableButton()
        {
            GetCurrentCollectionViewCell()?.DisableButton();
        }

        private void EnableButton()
        {
            GetCurrentCollectionViewCell()?.EnableButton();
        }

        private void SetText(string pickUpAddress, string destinationAddress = null, string transferRequestCost = null)
        {
            GetCurrentCollectionViewCell()?.SetText(pickUpAddress, destinationAddress, transferRequestCost);
        }

        private ITransferRequestCollectionViewCell GetCurrentCollectionViewCell()
        {
            var currentCellIndex = (int)this.CurrentMode;
            var currentCell = this.TransferRequestUICollectionView.CellForItem(NSIndexPath.FromItemSection(currentCellIndex, 0));

            return currentCell as ITransferRequestCollectionViewCell;
        }

        private void SetPickUpLocationUI(bool initialization)
        {
            DisableProgressBar();

            this.CurrentMode = Enums.TransferRequestMode.PickUp;

            var pickUpRect = this.TransferRequestUICollectionView.GetLayoutAttributesForItem(NSIndexPath.FromItemSection((int)Enums.TransferRequestMode.PickUp, 0)).Frame;
            this.TransferRequestUICollectionView.ScrollRectToVisible(pickUpRect, false);

            //Show the CheckBoxes
            this.TransferRequestCheckBoxesUITableView.Hidden = false;

            //Hide Back Button
            this.BackButton.Hidden = true;

            SetCheckBoxes(true, false, false);

            SetText(string.IsNullOrEmpty(this.PickUpAddress) ? "Current Location" : this.PickUpAddress);

            //Hide the middle red circle
            this.MapLoadingWrapperUIView.Hidden = true;
            this.MapLoadingAnimation.AnimationProgress = 0;
            this.MapLoadingAnimation.Stop();

            //Remove any polyline!
            RemoveAnyPolylineFromMap();

            if (initialization)
            {
                RemoveAllAnnotationsFromMap();

                if (this.PickUpLocation != null)
                {
                    MapView.SetRegion(new MKCoordinateRegion(new CLLocationCoordinate2D { Latitude = this.PickUpLocation.Latitude, Longitude = this.PickUpLocation.Longitude }, new MKCoordinateSpan(0.1, 0.1)), animated: false);
                    AddAnnotationOnMap(this.PickUpLocation);
                }

                EnableButton();
            }
        }

        private bool CheckLocationPermissions(CLAuthorizationStatus status)
        {
            if (status == CLAuthorizationStatus.Authorized || status == CLAuthorizationStatus.AuthorizedAlways || status == CLAuthorizationStatus.AuthorizedWhenInUse)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        #region UIMethods

        private void AddAnnotationOnMap(Location location)
        {
            switch (this.CurrentMode)
            {
                case Enums.TransferRequestMode.PickUp:
                    {
                        this.PickUpAnnotation = new MKPointAnnotation()
                        {
                            Title = iOSConstants.PickUpLocation,
                            Coordinate = new CLLocationCoordinate2D(location.Latitude, location.Longitude)
                        };
                        MapView.AddAnnotations(this.PickUpAnnotation);
                        break;
                    }
                case Enums.TransferRequestMode.Destination:
                    {
                        this.DestinationAnnotation = new MKPointAnnotation()
                        {
                            Title = iOSConstants.DestinationLocation,
                            Coordinate = new CLLocationCoordinate2D(location.Latitude, location.Longitude)
                        };
                        MapView.AddAnnotations(this.DestinationAnnotation);
                        break;
                    }
            }
        }

        private void SetCheckBoxes(bool currentLocationChecked = false, bool locationFromMapChecked = false, bool ilianthosHousesChecked = false)
        {
            var firstCell = this.TransferRequestCheckBoxesUITableView.CellAt(NSIndexPath.FromRowSection(0, 0));
            if (firstCell != null && firstCell.Tag == 0 && firstCell is CheckBoxUITableViewCell firstCheckBoxCell)
            {
                firstCheckBoxCell.CheckBoxLabel.Text = (this.CurrentMode == Enums.TransferRequestMode.PickUp) ? "Current Location" : Framework.Common.Constants.HotelName;
                if (this.CurrentMode == Enums.TransferRequestMode.PickUp)
                {
                    firstCell.Accessory = currentLocationChecked ? UITableViewCellAccessory.Checkmark : UITableViewCellAccessory.None;
                }
                else
                {
                    firstCell.Accessory = ilianthosHousesChecked ? UITableViewCellAccessory.Checkmark : UITableViewCellAccessory.None;
                }
            }

            var secondCell = this.TransferRequestCheckBoxesUITableView.CellAt(NSIndexPath.FromRowSection(1, 0));
            if (secondCell != null && secondCell.Tag == 1 && secondCell is CheckBoxUITableViewCell)
            {
                secondCell.Accessory = locationFromMapChecked ? UITableViewCellAccessory.Checkmark : UITableViewCellAccessory.None;
            }
        }

        private void SetLocationAndAddress(string finalAddress, Location location)
        {
            switch (this.CurrentMode)
            {
                case Enums.TransferRequestMode.PickUp:
                    this.PickUpLocation = location;
                    this.PickUpAddress = finalAddress;
                    break;
                case Enums.TransferRequestMode.Destination:
                    this.DestinationLocation = location;
                    this.DestinationAddress = finalAddress;
                    break;
            }
        }

        private void RemoveAnnotationFromMap()
        {
            switch (this.CurrentMode)
            {
                case Enums.TransferRequestMode.PickUp:
                    {
                        if (this.PickUpAnnotation != null)
                        {
                            MapView.RemoveAnnotation(this.PickUpAnnotation);
                            this.PickUpAnnotation = null;
                        }

                        break;
                    }
                case Enums.TransferRequestMode.Destination:
                    {
                        if (this.DestinationAnnotation != null)
                        {
                            MapView.RemoveAnnotation(this.DestinationAnnotation);
                            this.DestinationAnnotation = null;
                        }

                        break;
                    }
            }
        }

        private void RemoveAnyPolylineFromMap()
        {
            //Remove any polyline!
            if (this.Polyline != null)
            {
                MapView.RemoveOverlay(this.Polyline);
                this.Polyline = null;
            }
        }

        private void RemoveAllAnnotationsFromMap()
        {
            if (this.PickUpAnnotation != null)
            {
                MapView.RemoveAnnotation(this.PickUpAnnotation);
                this.PickUpAnnotation = null;
            }

            if (this.DestinationAnnotation != null)
            {
                MapView.RemoveAnnotation(this.DestinationAnnotation);
                this.DestinationAnnotation = null;
            }
        }

        private void AddAllAnnotationsToMap()
        {
            this.PickUpAnnotation = new MKPointAnnotation()
            {
                Title = iOSConstants.PickUpLocation,
                Coordinate = new CLLocationCoordinate2D(this.PickUpLocation.Latitude, this.PickUpLocation.Longitude)
            };

            this.DestinationAnnotation = new MKPointAnnotation()
            {
                Title = iOSConstants.DestinationLocation,
                Coordinate = new CLLocationCoordinate2D(this.DestinationLocation.Latitude, this.DestinationLocation.Longitude)
            };

            MapView.AddAnnotations(new IMKAnnotation[] { this.PickUpAnnotation, this.DestinationAnnotation });
        }

        private void DrawPolyline()
        {
            Task.Run(async () =>
            {
                List<Location> route = await GetRoute();
                InvokeOnMainThread(() =>
                {
                    if (route != null && this.CurrentMode == Enums.TransferRequestMode.RequestTransfer)
                    {
                        if (this.Polyline != null)
                        {
                            MapView.RemoveOverlay(this.Polyline);
                            this.Polyline = null;
                        }

                        this.Polyline = MKPolyline.FromCoordinates(route.Select(item => new CLLocationCoordinate2D { Latitude = item.Latitude, Longitude = item.Longitude }).ToArray());

                        MapView.AddOverlay(this.Polyline);

                    }
                });
            });
        }

        private async Task<List<Location>> GetRoute()
        {
            List<Location> routePoints = null;

            this.GetRouteCts?.Cancel();
            this.GetRouteCts = new CancellationTokenSource();

            try
            {
                var lat1 = this.PickUpLocation.Latitude.ToString();
                var lon1 = this.PickUpLocation.Longitude.ToString();
                var lat2 = this.DestinationLocation.Latitude.ToString();
                var lon2 = this.DestinationLocation.Longitude.ToString();

                String url = "https://maps.googleapis.com/maps/api/directions/json?origin=" + lat1 + "," + lon1 + "&destination=" + lat2 + "," + lon2 + "&sensor=false&units=metric" + "&key=AIzaSyDkzGg1PQ62RoYv6WAMvGi1PmNdXqO-99Q";

                using (var httpClient = new HttpClient())
                {
                    Task<HttpResponseMessage> getRoutesTask = httpClient.GetAsync(url, this.GetRouteCts.Token);

                    var resultsresponse = await getRoutesTask;

                    var responseString = await resultsresponse.Content.ReadAsStringAsync();

                    var responseObject = Newtonsoft.Json.JsonConvert.DeserializeObject<GoogleDirectionsObject>(responseString);

                    routePoints = PolylineDecoder.DecodePolylinePoints(responseObject.routes.First().overview_polyline.points);
                }
            }
            catch (Exception ex) when (ex is OperationCanceledException)
            {
                return null;
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }

            return routePoints;
        }

        #endregion

        #region Actions
        private void RequestTransfer()
        {
            Task.Run(async () =>
            {
                var appCenterInstallId = (UIApplication.SharedApplication.Delegate as AppDelegate)?.InstallationId;
                var reservationCode = (await SecureStorage.GetAsync("ReservationCode")).ToString();
                var roomNumber = (await SecureStorage.GetAsync("RoomNumber")).ToString();
                var email = (await SecureStorage.GetAsync("Email")).ToString();
                var userIdentifier = Common.GetUserIdentifier(roomNumber, email);

                this.TransferRequest = TransferRequestModelsFactory.NewTransferRequest(this.TransferRequestCost, userIdentifier, appCenterInstallId, reservationCode, this.PickUpLocation, this.DestinationLocation, this.PickUpAddress, this.DestinationAddress, null);

                try
                {
                    var databaseReference = ServicesProvider.FirebaseClient.Instance.GetReferenceFromUrl(Framework.Helpers.Utils.GetServiceRequestUrl<TransferRequest>());

                    var childReference = databaseReference.GetChildByAutoId();

                    childReference.SetValue(TransferRequestModelsFactory.ToMutableDictionary(this.TransferRequest));

                    this.TransferRequest.Key = childReference.Key;

                    HandleFirebaseTransferResponse();
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);

                    ServicesProvider.AlertProvider.Show(iOSConstants.GeneralErrorMessage);
                }
            });
        }

        private void CheckForInProgressTransferRequests()
        {
            this.FirebaseCheckForInProgressTransferRequestsQuery?.RemoveAllObservers();

            var installationId = (UIApplication.SharedApplication.Delegate as AppDelegate)?.InstallationId;

            this.FirebaseCheckForInProgressTransferRequestsQuery = this.FirebaseCheckForInProgressTransferRequestsQuery ??
                ServicesProvider.FirebaseClient.Instance
                    .GetReferenceFromUrl(Framework.Helpers.Utils.GetServiceRequestUrl<TransferRequest>())
                    .GetQueryOrderedByChild("InstallationId_Status").GetQueryEqualToValue(new NSString($"{installationId}_{((int)Enums.TransferRequestStatus.InProgress).ToString()}")).GetQueryLimitedToFirst(1);

            this.FirebaseCheckForInProgressTransferRequestsQuery.ObserveSingleEvent(DataEventType.Value, (snapshot) =>
            {
                string transferRequestKey = string.Empty;
                if (snapshot != null && snapshot.HasChildren)
                {
                    var transferRequest = TransferRequestModelsFactory.FromFirebaseObject(snapshot);
                    transferRequestKey = transferRequest.Key;
                }
                HandleCheckForInProgressTransferRequests(transferRequestKey);
            });
        }

        private async Task SendTransferRequestNotificationToPartner(string key)
        {
            try
            {
                var serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
                var firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();

                var headers = new Dictionary<string, string>();
                headers.Add("ServerAPIToken", serverAPIToken);
                headers.Add("FirebaseUserToken", firebaseUserToken);

                await iOSUtils.GetJson(Urls.GetSendTransferRequestNotificationToPartnerUrl(key), CancellationToken.None, headers);                
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        #endregion

        #region Handlers

        private void HandleCheckForInProgressTransferRequests(string transferRequestInProgressKey)
        {
            if (!string.IsNullOrWhiteSpace(transferRequestInProgressKey))
            {
                this.TransferRequestInProgressKey = transferRequestInProgressKey;
                ServicesProvider.AlertProvider.Show(iOSConstants.TransferRequestInProgressFound, new TransferRequestInProgressAlertClickListener(this));
            }
            else
            {
                DisableProgressBar();
                EnableButton();
            }
        }

        private void HandleTransferRequestInProgressFound()
        {
            //goto TransferInProgressViewController
            if (!((UIApplication.SharedApplication.Delegate as AppDelegate)?.Window?.RootViewController is MainController mainController))
                return;

            var servicesUiNavigationController = mainController.ViewControllers.ToList().FirstOrDefault(controller => controller.Title == iOSEnums.NavigationControllers.ServicesUINavigationController.ToString());
            var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.TransferInProgressViewController.ToString());


            if (!(targetViewController is TransferInProgressViewController transferInProgressViewController))
                return;

            transferInProgressViewController.CurrentTransferInProgressKey = this.TransferRequestInProgressKey;

            (servicesUiNavigationController as UINavigationController)?.PushViewController(targetViewController, true);
        }

        private void HandleFirebaseTransferResponse()
        {
            //Send Notification to Transfer Request Partner
            Task.Run(async () =>
            {
                await SendTransferRequestNotificationToPartner(this.TransferRequest.Key);
            });

            CreateTransferRequestSubscription(this.TransferRequest.Key);

            this.FirebaseStatusDatabaseReference?.RemoveAllObservers();

            this.FirebaseStatusDatabaseReference = ServicesProvider.FirebaseClient.Instance.GetReferenceFromUrl(Framework.Helpers.Utils.GetServiceRequestUrl<TransferRequest>()).GetChild(this.TransferRequest.Key).GetChild("Status");

            this.FirebaseStatusDatabaseReference.ObserveEvent(DataEventType.Value, snapshot =>
            {
                var transferRequestModel = TransferRequestModelsFactory.FromStatusAndKey((snapshot.GetValue()).ToString(), this.TransferRequest.Key);

                if (transferRequestModel.Status == Enums.TransferRequestStatus.Received)
                {

                }
                else
                {
                    DisableProgressBar();
                    this.TransferRequestSubject?.OnNext(transferRequestModel);
                }
            });
        }

        private void CreateTransferRequestSubscription(string key)
        {
            DisposeTransferRequestSubscriptions();

            this.TransferRequestSubject = new Subject<TransferRequest>();

            Func<Exception, IObservable<TransferRequest>> myExceptionHandler = (ex) =>
            {
                if (ex is TimeoutException)
                {
                    this.TransferRequestNoDriverResponseEllapsedTime += 15;
                    var minutes = (TimeSpan.FromSeconds(this.TransferRequestNoDriverResponseEllapsedTime)).Minutes;
                    var keepwaiting = minutes < 3;

                    InvokeOnMainThread(() =>
                    {
                        var minutesString = string.Empty;

                        if (minutes >= 1)
                        {
                            minutesString = minutes.ToString();
                            if (this.TransferRequestNoDriverResponseEllapsedTime % 60 == 30)
                            {
                                minutesString += ".5";
                            }
                            else if ((this.TransferRequestNoDriverResponseEllapsedTime - 15) > 0 && (this.TransferRequestNoDriverResponseEllapsedTime - 15) % 60 == 30)
                            {
                                minutesString += ".5";
                            }
                        }

                        if (keepwaiting)
                        {
                            var replacementmessage = !string.IsNullOrEmpty(minutesString) ? $"{minutesString} minute(s)" : $"{this.TransferRequestNoDriverResponseEllapsedTime} seconds";

                            var message = "{0} passed and no driver responding. You can wait a little longer or cancel you request.";

                            if (this.TransferRequestDialog != null && UIHelpers.IsViewConstrollerVisible(this.TransferRequestDialog))
                            {
                                this.TransferRequestDialog.SetMessageAndAnimation(String.Format(message, replacementmessage), cancelAnimation: false);
                            }
                            else
                            {
                                this.TransferRequestDialog?.DismissViewController(false, null);
                                this.TransferRequestDialog = CustomAlertViewController.Create();
                                this.TransferRequestDialog.Show(String.Format(message, "15 seconds"),
                                                                "Cancel", null, "transfer_request_loading",
                                                                new TransferAlertDialogClickListener(this, Enums.TransferRequestStatus.UserCanceled), false);
                            }
                        }
                        //After 3 minutes do not let the user wait any more - promt cancel dialog
                        else
                        {
                            var message = "Seems that no driver is available at this time.Please try again later.";

                            if (this.TransferRequestDialog != null && UIHelpers.IsViewConstrollerVisible(this.TransferRequestDialog))
                            {
                                this.TransferRequestDialog.SetMessageAndAnimation(message, cancelAnimation: true);
                                this.TransferRequestDialog.SetPositiveButtonText("OK");
                            }
                            else
                            {
                                this.TransferRequestDialog?.DismissViewController(false, null);
                                this.TransferRequestDialog = CustomAlertViewController.Create();
                                this.TransferRequestDialog.Show(message,
                                                                "Cancel", null, "transfer_request_loading",
                                                                new TransferAlertDialogClickListener(this, Enums.TransferRequestStatus.UserCanceled), false);
                            }
                        }

                    });

                    if (keepwaiting)
                    {
                        return this.TransferRequestObservable;
                    }
                    else
                    {
                        DisposeFirebaseSubscriptions();
                        DisposeTransferRequestSubscriptions();

                        return Observable.Empty<TransferRequest>();
                    }
                }
                else
                {
                    DisposeFirebaseSubscriptions();
                    DisposeTransferRequestSubscriptions();

                    return Observable.Empty<TransferRequest>();
                }
            };

            this.TransferRequestObservable = this.TransferRequestSubject.AsObservable()
            .Timeout(TimeSpan.FromSeconds(15))
            .Catch(myExceptionHandler);

            InvokeOnMainThread(() =>
            {
                this.TransferRequestSubscription = this.TransferRequestObservable.SubscribeOn(TaskPoolScheduler.Default).ObserveOn(SynchronizationContext.Current)
                .Subscribe(onNext: (response) =>
                {
                    //Hide any timeout pop ups 
                    this.TransferRequestDialog = this.TransferRequestDialog ?? CustomAlertViewController.Create();

                    if (response.Status == Enums.TransferRequestStatus.Accepted)
                    {
                        DisposeFirebaseSubscriptions();
                        DisposeTransferRequestSubscriptions();

                        var message = "Driver Accepted your request! \n Press OK!";

                        if (this.TransferRequestDialog != null && UIHelpers.IsViewConstrollerVisible(this.TransferRequestDialog))
                        {
                            this.TransferRequestDialog.SetMessagePositiveButtonTextAnimationAndListener(message, "OK!", true, new TransferAlertDialogClickListener(this, response.Status));
                        }
                        else
                        {
                            this.TransferRequestDialog?.DismissViewController(false, null);
                            this.TransferRequestDialog = CustomAlertViewController.Create();
                            this.TransferRequestDialog.Show(message, "OK!", string.Empty, "transfer_request_loading", new TransferAlertDialogClickListener(this, response.Status), true);
                        }
                    }
                    else if (response.Status == Enums.TransferRequestStatus.Received)
                    {

                    }
                    else if (response.Status == Enums.TransferRequestStatus.Declined)
                    {
                        DisposeFirebaseSubscriptions();
                        DisposeTransferRequestSubscriptions();

                        var message = "Driver Declined your request";

                        if (this.TransferRequestDialog != null && UIHelpers.IsViewConstrollerVisible(this.TransferRequestDialog))
                        {
                            this.TransferRequestDialog.SetMessagePositiveButtonTextAnimationAndListener(message, "OK", true, new TransferAlertDialogClickListener(this, response.Status));
                        }
                        else
                        {
                            this.TransferRequestDialog?.DismissViewController(false, null);
                            this.TransferRequestDialog = CustomAlertViewController.Create();
                            this.TransferRequestDialog.Show(message, "OK", string.Empty, "transfer_request_loading", new TransferAlertDialogClickListener(this, response.Status), true);
                        }

                        EnableButton();
                    }
                });
            });
        }

        public void HandleTransferRequestCollectionViewScrollEnded()
        {
            //Scrolled from PickUp To Destination 
            if (this.CurrentMode == Enums.TransferRequestMode.PickUp)
            {
                RemoveAnnotationFromMap();

                this.CurrentMode = Enums.TransferRequestMode.Destination;

                //Show the middle red circle
                this.MapLoadingWrapperUIView.Hidden = false;
                this.MapLoadingAnimation.AnimationProgress = 0;
                this.MapLoadingAnimation.Pause();

                //Show the CheckBoxes
                this.TransferRequestCheckBoxesUITableView.Hidden = false;

                //Show Back Button
                this.BackButton.Hidden = true;

                SetCheckBoxes(currentLocationChecked: false, locationFromMapChecked: true, ilianthosHousesChecked: false);

                DisableButton();

                SetText(string.Empty, "Move Map");
            }
            //Scrolled from Destination to Request Transfer
            else if (this.CurrentMode == Enums.TransferRequestMode.Destination)
            {
                this.CurrentMode = Enums.TransferRequestMode.RequestTransfer;

                RemoveAllAnnotationsFromMap();

                AddAllAnnotationsToMap();

                //Hide checkBoxes
                this.TransferRequestCheckBoxesUITableView.Hidden = true;

                //Show Back Button
                this.BackButton.Hidden = false;

                //Hide the circle red image
                this.MapLoadingWrapperUIView.Hidden = true;
                this.MapLoadingAnimation.AnimationProgress = 0;
                this.MapLoadingAnimation.Stop();

                EnableButton();

                //Draw polyline                             
                DrawPolyline();

                //Evaluate cost
                var distanceInKm = Location.CalculateDistance(this.PickUpLocation, this.DestinationLocation, DistanceUnits.Kilometers);
                this.TransferRequestCost = ((int)(distanceInKm * Framework.Common.Constants.TransferCostPerKilometer)).ToString();//Charge: 3 Euro per km

                //Set the texts
                var euroSymbol = new NSString(NSData.FromString(new NSString("\\u20AC"), NSStringEncoding.UTF8), NSStringEncoding.NonLossyASCII);

                SetText(this.PickUpAddress, this.DestinationAddress, $"Cost \n {this.TransferRequestCost} {euroSymbol}");
            }
            //Scrolled Back from RequestTransfer to Pick Up
            //else if (this.CurrentMode == Enums.TransferRequestMode.RequestTransfer)
            //{
            //  this.CurrentMode = Enums.TransferRequestMode.PickUp;
            //}
            //Scrolled Back from Destination to PickUp
            //else if (this.CurrentMode == Enums.TransferRequestMode.Destination)
            //{ 
            //   this.CurrentMode = Enums.TransferRequestMode.PickUp;
            //}
        }

        public void HandleMapScrollEnded()
        {
            if (this.CurrentMode == Enums.TransferRequestMode.RequestTransfer)
                return;

            var centerLocation = new Location { Latitude = MapView.CenterCoordinate.Latitude, Longitude = MapView.CenterCoordinate.Longitude };

            EnableProgressBar();

            Task.Run(async () =>
            {
                var centerAddress = await GetAddress(centerLocation);
                InvokeOnMainThread(() =>
                {
                    HandleLocationAndAddress(centerAddress, centerLocation);
                });
            });
        }

        public void HandleMapScrollStarted()
        {
            if (this.CurrentMode == Enums.TransferRequestMode.RequestTransfer)
                return;

            DisableButton();

            //Set Check Boxes
            SetCheckBoxes(currentLocationChecked: false, locationFromMapChecked: true);

            //Remove the annotation
            RemoveAnnotationFromMap();

            //Show the middle red circle animating
            this.MapLoadingWrapperUIView.Hidden = false;
            if (!this.MapLoadingAnimation.IsAnimationPlaying)
            {
                this.MapLoadingAnimation.AnimationProgress = 0;
                this.MapLoadingAnimation.Play();
            }
        }

        public void HandleLocationAndAddress(string address, Location location)
        {
            //Determine if they go back home
            var finalAddress = address;

            if (string.IsNullOrEmpty(finalAddress))
            {
                if (this.CurrentMode == Enums.TransferRequestMode.PickUp)
                {
                    finalAddress = "Point A on Map";
                }
                if (this.CurrentMode == Enums.TransferRequestMode.Destination)
                {
                    finalAddress = "Point B on Map";
                }
            }

            if (location.Latitude.Equals(Framework.Common.Constants.HotelLatitude) && location.Longitude.Equals(Framework.Common.Constants.HotelLongitude))
            {
                finalAddress = Framework.Common.Constants.HotelName;
            }

            //Set the location text
            if (this.CurrentMode == Enums.TransferRequestMode.PickUp)
            {
                SetText(finalAddress);
            }
            else if (this.CurrentMode == Enums.TransferRequestMode.Destination)
            {
                SetText(string.Empty, finalAddress);
            }
            else
            {
                return;
            }

            //Set the Map - TODO: is this needed?
            //CameraUpdate cameraUpdate = CameraUpdateFactory.NewLatLngZoom(setLatLng, mMap.CameraPosition.Zoom);
            //mMap.MoveCamera(cameraUpdate);

            //Hide the progress bar
            DisableProgressBar();

            //Set the current location
            SetLocationAndAddress(finalAddress, location);

            //Remove Previous Annotation
            RemoveAnnotationFromMap();

            //Add Annotation
            AddAnnotationOnMap(location);

            //Hide the middle red circle
            this.MapLoadingWrapperUIView.Hidden = true;
            this.MapLoadingAnimation.AnimationProgress = 0;
            this.MapLoadingAnimation.Stop();

            //Enable next button
            EnableButton();
        }

        public void HandleCheckBoxSelected(int selection)
        {
            if (this.CurrentMode == Enums.TransferRequestMode.PickUp)
            {
                switch (selection)
                {
                    case 0:
                        {
                            if (this.TransferRequestCheckBoxesUITableView.VisibleCells.FirstOrDefault(cell => cell.Tag == 0)?.Accessory == UITableViewCellAccessory.Checkmark)
                            {
                                return;
                            }

                            SetCheckBoxes(currentLocationChecked: true, locationFromMapChecked: false);

                            DisableButton();

                            EnableProgressBar();

                            RemoveAnnotationFromMap();

                            Task.Run(async () =>
                            {
                                this.PickUpLocation = await GetCurrentLocation();
                                this.PickUpAddress = await GetAddress(this.PickUpLocation);
                                InvokeOnMainThread(() =>
                                {
                                    if (this.PickUpLocation != null)
                                    {
                                        (MapView.Delegate as TransferRequestMapViewDelegate).EventsEnabled = false;

                                        MapView.SetRegion(new MKCoordinateRegion(new CLLocationCoordinate2D { Latitude = this.PickUpLocation.Latitude, Longitude = this.PickUpLocation.Longitude }, new MKCoordinateSpan(0.1, 0.1)), animated: false);

                                        (MapView.Delegate as TransferRequestMapViewDelegate).EventsEnabled = true;

                                        AddAnnotationOnMap(this.PickUpLocation);

                                        SetLocationAndAddress(this.PickUpAddress, this.PickUpLocation);

                                        SetText(string.IsNullOrEmpty(this.PickUpAddress) ? "Current Location" : this.PickUpAddress);

                                        EnableButton();

                                        DisableProgressBar();
                                    }
                                });
                            });

                            break;
                        }
                    case 1:
                        {
                            if (this.TransferRequestCheckBoxesUITableView.VisibleCells.FirstOrDefault(cell => cell.Tag == 1)?.Accessory == UITableViewCellAccessory.Checkmark)
                            {
                                return;
                            }

                            SetCheckBoxes(currentLocationChecked: false, locationFromMapChecked: true);

                            RemoveAnnotationFromMap();

                            //Show the middle red circle
                            this.MapLoadingWrapperUIView.Hidden = false;
                            this.MapLoadingAnimation.AnimationProgress = 0;
                            this.MapLoadingAnimation.Pause();

                            SetText("Move Map");

                            DisableButton();

                            break;
                        }
                }
            }

            if (this.CurrentMode == Enums.TransferRequestMode.Destination)
            {
                switch (selection)
                {
                    case 0:
                        {
                            if (this.TransferRequestCheckBoxesUITableView.VisibleCells.FirstOrDefault(cell => cell.Tag == 0)?.Accessory == UITableViewCellAccessory.Checkmark)
                            {
                                return;
                            }

                            SetCheckBoxes(currentLocationChecked: false, locationFromMapChecked: false, ilianthosHousesChecked: true);

                            RemoveAnnotationFromMap();

                            SetLocationAndAddress(Framework.Common.Constants.HotelName, new Location { Latitude = Framework.Common.Constants.HotelLatitude, Longitude = Framework.Common.Constants.HotelLongitude });

                            SetText(string.Empty, Framework.Common.Constants.HotelName);

                            (MapView.Delegate as TransferRequestMapViewDelegate).EventsEnabled = false;

                            MapView.SetRegion(new MKCoordinateRegion(new CLLocationCoordinate2D { Latitude = this.PickUpLocation.Latitude, Longitude = this.PickUpLocation.Longitude }, new MKCoordinateSpan(0.1, 0.1)), animated: false);

                            (MapView.Delegate as TransferRequestMapViewDelegate).EventsEnabled = true;

                            AddAnnotationOnMap(this.DestinationLocation);

                            EnableButton();

                            break;
                        }
                    case 1:
                        {
                            if (this.TransferRequestCheckBoxesUITableView.VisibleCells.FirstOrDefault(cell => cell.Tag == 1)?.Accessory == UITableViewCellAccessory.Checkmark)
                            {
                                return;
                            }

                            SetCheckBoxes(currentLocationChecked: false, locationFromMapChecked: true, ilianthosHousesChecked: false);

                            RemoveAnnotationFromMap();

                            //Show the middle red circle
                            this.MapLoadingWrapperUIView.Hidden = false;
                            this.MapLoadingAnimation.AnimationProgress = 0;
                            this.MapLoadingAnimation.Pause();

                            SetText(string.Empty, "Move Map");

                            DisableButton();

                            break;
                        }
                }
            }
        }

        private void HandleTransferRequestDialogSelection(Enums.TransferRequestStatus action)
        {
            switch (action)
            {
                case Enums.TransferRequestStatus.Accepted:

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

                            paymentViewController.RequestKey = this.TransferRequest.Key;
                            paymentViewController.RequestType = Enums.PaymentType.TransferRequest.ToString();
                            paymentViewController.FirebaseUserToken = currentFirebaseUserToken;
                            paymentViewController.ClosePaymentAfterResponse = (!string.IsNullOrEmpty(this.TransferRequest.ScheduleTime)).ToString();

                            (servicesUiNavigationController as UINavigationController)?.PushViewController(paymentViewController, true);

                        });
                    });

                    break;
                case Enums.TransferRequestStatus.UserCanceled:

                    //Pressed Cancel - do not wait any more and cancel the request
                    DisposeFirebaseSubscriptions();

                    //Update the status of the transfer request to canceled
                    UpdateTransferRequestStatus(Enums.TransferRequestStatus.UserCanceled);

                    this.TransferRequestNoDriverResponseEllapsedTime = default(int);

                    DisposeTransferRequestSubscriptions();

                    EnableButton();
                    DisableProgressBar();

                    break;
                case Enums.TransferRequestStatus.Declined:
                    //The diver denied the request
                    break;
            }

            this.TransferRequestDialog?.DismissViewController(false, null);
            this.TransferRequestDialog = null;
        }
        #endregion

        #region CollectionView

        private interface ITransferRequestCollectionViewCell
        {
            void SetText(string text, string text2 = null, string text3 = null);
            void DisableProgressBar();
            void EnableProgressBar();
            void EnableButton();
            void DisableButton();
            bool IsOperationInProgress();
            void SetOnClickListener(IOnClickListener onclickListener);
        }

        private class PickUpCollectionViewCell : UICollectionViewCell, ITransferRequestCollectionViewCell
        {
            private IOnClickListener ClickListener { get; set; }
            private IDisposable PickUpLocationClickObservable;

            [Export("initWithFrame:")]
            public PickUpCollectionViewCell(CGRect frame) : base(frame)
            {
                ContentView.Layer.BorderColor = UIColor.Clear.CGColor;
                ContentView.Layer.BorderWidth = 0.0f;
                ContentView.BackgroundColor = UIColor.Clear;

                this.PickUpCell = TransferRequestPickUpCell.Create();
                this.PickUpCell.Frame = ContentView.Frame;
                this.PickUpCell.Center = ContentView.Center;
                ContentView.AddSubview(this.PickUpCell);
            }

            TransferRequestPickUpCell PickUpCell;

            public void SetText(string text, string text2 = null, string text3 = null)
            {
                this.PickUpCell.PickUpAdrressLabel.Text = text;
            }

            public void DisableProgressBar()
            {
                this.PickUpCell.PickUpLocationLoading.StopAnimating();
                this.PickUpCell.PickUpLocationLoading.Hidden = true;
            }

            public void EnableProgressBar()
            {
                this.PickUpCell.PickUpLocationLoading.Hidden = false;
                this.PickUpCell.PickUpLocationLoading.StartAnimating();
            }

            public void EnableButton()
            {
                this.PickUpCell.PickUpLocationButton.Enabled = true;
                this.PickUpCell.PickUpLocationButton.Alpha = (nfloat)1.0;
            }

            public void DisableButton()
            {
                this.PickUpCell.PickUpLocationButton.Enabled = false;
                this.PickUpCell.PickUpLocationButton.Alpha = (nfloat)0.5;
            }

            public bool IsOperationInProgress()
            {
                return this.PickUpCell.PickUpLocationLoading.IsAnimating;
            }

            public void SetOnClickListener(IOnClickListener onclickListener)
            {
                this.ClickListener = this.ClickListener ?? onclickListener;

                this.PickUpLocationClickObservable = this.PickUpLocationClickObservable ?? Observable.FromEventPattern(
                handler => this.PickUpCell.PickUpLocationButton.TouchUpInside += handler,
                handler => this.PickUpCell.PickUpLocationButton.TouchUpInside -= handler)
                .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Framework.Common.Constants.ThrottleMillisecondsSecondsDuration)))
                .SelectMany(x => x.Take(1))
                .SubscribeOn(TaskPoolScheduler.Default)
                .ObserveOn(SynchronizationContext.Current)
                .Subscribe(onNext: (obj) =>
                {
                    this.ClickListener.OnClick();
                });
            }

            public override bool CanPerform(Selector action, NSObject withSender)
            {
                return true;
            }

            protected override void Dispose(bool disposing)
            {
                this.ClickListener = null;
                this.PickUpLocationClickObservable?.Dispose();
                base.Dispose(disposing);
            }
        }

        private class DestinationCollectionViewCell : UICollectionViewCell, ITransferRequestCollectionViewCell
        {
            private IOnClickListener ClickListener { get; set; }
            private IDisposable DestinationLocationClickObservable;

            [Export("initWithFrame:")]
            public DestinationCollectionViewCell(CGRect frame) : base(frame)
            {
                ContentView.Layer.BorderColor = UIColor.Clear.CGColor;
                ContentView.Layer.BorderWidth = 0.0f;
                ContentView.BackgroundColor = UIColor.Clear;


                this.DestinationCell = TransferRequestDestinationCell.Create();
                this.DestinationCell.Frame = ContentView.Frame;
                this.DestinationCell.Center = ContentView.Center;
                ContentView.AddSubview(this.DestinationCell);
            }

            TransferRequestDestinationCell DestinationCell;

            public void SetText(string text, string text2 = null, string text3 = null)
            {
                this.DestinationCell.DestinationAdrressLabel.Text = text2;
            }

            public void DisableProgressBar()
            {
                this.DestinationCell.DestinationLocationLoading.StopAnimating();
                this.DestinationCell.DestinationLocationLoading.Hidden = true;
            }

            public void EnableProgressBar()
            {
                this.DestinationCell.DestinationLocationLoading.Hidden = false;
                this.DestinationCell.DestinationLocationLoading.StartAnimating();
            }

            public bool IsOperationInProgress()
            {
                return this.DestinationCell.DestinationLocationLoading.IsAnimating;
            }

            public void EnableButton()
            {
                this.DestinationCell.DestinationLocationButton.Enabled = true;
                this.DestinationCell.DestinationLocationButton.Alpha = (nfloat)1.0;
            }

            public void DisableButton()
            {
                this.DestinationCell.DestinationLocationButton.Enabled = false;
                this.DestinationCell.DestinationLocationButton.Alpha = (nfloat)0.5;
            }

            public void SetOnClickListener(IOnClickListener onclickListener)
            {
                this.ClickListener = this.ClickListener ?? onclickListener;

                this.DestinationLocationClickObservable = this.DestinationLocationClickObservable ?? Observable.FromEventPattern(
                handler => this.DestinationCell.DestinationLocationButton.TouchUpInside += handler,
                handler => this.DestinationCell.DestinationLocationButton.TouchUpInside -= handler)
                .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Framework.Common.Constants.ThrottleMillisecondsSecondsDuration)))
                .SelectMany(x => x.Take(1))
                .SubscribeOn(TaskPoolScheduler.Default)
                .ObserveOn(SynchronizationContext.Current)
                .Subscribe(onNext: (obj) =>
                {
                    this.ClickListener.OnClick();
                });
            }

            public override bool CanPerform(Selector action, NSObject withSender)
            {
                return true;
            }

            protected override void Dispose(bool disposing)
            {
                this.ClickListener = null;
                this.DestinationLocationClickObservable?.Dispose();
                base.Dispose(disposing);
            }
        }

        private class RequestTransferCollectionViewCell : UICollectionViewCell, ITransferRequestCollectionViewCell
        {
            private IOnClickListener ClickListener { get; set; }
            private IDisposable RequestTransferClickObservable;

            [Export("initWithFrame:")]
            public RequestTransferCollectionViewCell(CGRect frame) : base(frame)
            {
                ContentView.Layer.BorderColor = UIColor.Clear.CGColor;
                ContentView.Layer.BorderWidth = 0.0f;
                ContentView.BackgroundColor = UIColor.Clear;

                this.RequestTransferCell = RequestTransferCell.Create();
                this.RequestTransferCell.Frame = ContentView.Frame;
                this.RequestTransferCell.Center = ContentView.Center;
                ContentView.AddSubview(this.RequestTransferCell);
            }

            RequestTransferCell RequestTransferCell;

            public void SetText(string text, string text2 = null, string text3 = null)
            {
                this.RequestTransferCell.PickUpAddressLabel.Text = text;
                this.RequestTransferCell.DestinationAddressLabel.Text = text2;
                this.RequestTransferCell.CostLabel.Text = text3;
            }

            public void DisableProgressBar()
            {
                this.RequestTransferCell.RequestTransferActivityIndicator.StopAnimating();
                this.RequestTransferCell.RequestTransferActivityIndicator.Hidden = true;
            }

            public void EnableProgressBar()
            {
                this.RequestTransferCell.RequestTransferActivityIndicator.Hidden = false;
                this.RequestTransferCell.RequestTransferActivityIndicator.StartAnimating();
            }

            public bool IsOperationInProgress()
            {
                return this.RequestTransferCell.RequestTransferActivityIndicator.IsAnimating;
            }

            public void EnableButton()
            {
                this.RequestTransferCell.SendTransferRequestButton.Enabled = true;
                this.RequestTransferCell.SendTransferRequestButton.Alpha = (nfloat)1.0;
            }

            public void DisableButton()
            {
                this.RequestTransferCell.SendTransferRequestButton.Enabled = false;
                this.RequestTransferCell.SendTransferRequestButton.Alpha = (nfloat)0.5;
            }

            public void SetOnClickListener(IOnClickListener onclickListener)
            {
                this.ClickListener = this.ClickListener ?? onclickListener;

                this.RequestTransferClickObservable = this.RequestTransferClickObservable ?? Observable.FromEventPattern(
                handler => this.RequestTransferCell.SendTransferRequestButton.TouchUpInside += handler,
                handler => this.RequestTransferCell.SendTransferRequestButton.TouchUpInside -= handler)
                .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Framework.Common.Constants.ThrottleMillisecondsSecondsDuration)))
                .SelectMany(x => x.Take(1))
                .SubscribeOn(TaskPoolScheduler.Default)
                .ObserveOn(SynchronizationContext.Current)
                .Subscribe(onNext: (obj) =>
                {
                    this.ClickListener.OnClick();
                });
            }

            public override bool CanPerform(Selector action, NSObject withSender)
            {
                return true;
            }

            protected override void Dispose(bool disposing)
            {
                this.ClickListener = null;
                this.RequestTransferClickObservable?.Dispose();
                base.Dispose(disposing);
            }
        }

        public class TransferRequestCollectionViewDataSource : UICollectionViewDataSource
        {
            private IOnClickListener ClickListener { get; set; }

            static NSString PickUpCellId = new NSString("PickUpCellId");
            static NSString DestinationCellId = new NSString("DestinationCellId");
            static NSString TransferRequestCellId = new NSString("RequestTransferCellId");
            private List<Enums.TransferRequestMode> Modes { get; set; }

            public TransferRequestCollectionViewDataSource(List<Enums.TransferRequestMode> modes, IOnClickListener clickListener)
            {
                this.Modes = modes;
                this.ClickListener = clickListener;
            }

            public override nint NumberOfSections(UICollectionView collectionView)
            {
                return 1;
            }

            public override nint GetItemsCount(UICollectionView collectionView, nint section)
            {
                return this.Modes.Count;
            }

            public override UICollectionViewCell GetCell(UICollectionView collectionView, NSIndexPath indexPath)
            {
                UICollectionViewCell itemCell = null;

                switch ((int)indexPath.Item)
                {
                    case (int)Enums.TransferRequestMode.PickUp:
                        {
                            itemCell = (UICollectionViewCell)collectionView.DequeueReusableCell(PickUpCellId, indexPath);
                            itemCell.Tag = 0;
                            break;
                        }
                    case (int)Enums.TransferRequestMode.Destination:
                        {
                            itemCell = (UICollectionViewCell)collectionView.DequeueReusableCell(DestinationCellId, indexPath);
                            itemCell.Tag = 1;
                            break;
                        }
                    case (int)Enums.TransferRequestMode.RequestTransfer:
                        {
                            itemCell = (UICollectionViewCell)collectionView.DequeueReusableCell(TransferRequestCellId, indexPath);
                            itemCell.Tag = 2;
                            break;
                        }
                    default:
                        {
                            break;
                        }
                }
                (itemCell as ITransferRequestCollectionViewCell)?.SetOnClickListener(this.ClickListener);
                return itemCell;
            }
        }

        public class TransferRequestCollectionViewLayout : UICollectionViewFlowLayout
        {
            public TransferRequestCollectionViewLayout()
            {
                ItemSize = new CGSize(UIHelpers.GetScreenWidth(), UIHelpers.GetTransferRequestCellHeight());
                ScrollDirection = UICollectionViewScrollDirection.Horizontal;
                MinimumLineSpacing = 0.0f;
            }
        }

        private class TransferRequestDecorationView : UICollectionReusableView
        {
            [Export("initWithFrame:")]
            public TransferRequestDecorationView(CGRect frame) : base(frame)
            {
                BackgroundColor = UIColor.Clear;
            }
        }

        private class TransferRequestCollectionViewDelegate : UICollectionViewDelegateFlowLayout
        {
            private WeakReference<TransferRequestViewController> WeakTransferRequestViewController;

            public TransferRequestCollectionViewDelegate(TransferRequestViewController transferRequestViewController)
            {
                this.WeakTransferRequestViewController = new WeakReference<TransferRequestViewController>(transferRequestViewController);
            }

            public override bool ShouldHighlightItem(UICollectionView collectionView, NSIndexPath indexPath)
            {
                return false;
            }

            public override bool CanPerformAction(UICollectionView collectionView, Selector action, NSIndexPath indexPath, NSObject sender)
            {
                return true;
            }

            public override void PerformAction(UICollectionView collectionView, Selector action, NSIndexPath indexPath, NSObject sender)
            {

            }

            public override CGSize GetSizeForItem(UICollectionView collectionView, UICollectionViewLayout layout, NSIndexPath indexPath)
            {
                return new CGSize(UIHelpers.GetScreenWidth(), UIHelpers.GetTransferRequestCellHeight());
            }

            [Export("scrollViewDidEndScrollingAnimation:")]
            public override void ScrollAnimationEnded(UIScrollView scrollView)
            {
                this.WeakTransferRequestViewController.TryGetTarget(out TransferRequestViewController transferRequestViewController);
                transferRequestViewController?.HandleTransferRequestCollectionViewScrollEnded();
            }
        }

        #endregion

        #region CheckBoxes Table
        private class CheckBoxesTableViewSource : UITableViewSource
        {
            private WeakReference<TransferRequestViewController> WeakTransferRequestViewController;

            public CheckBoxesTableViewSource(TransferRequestViewController transferRequestViewController)
            {
                this.WeakTransferRequestViewController = new WeakReference<TransferRequestViewController>(transferRequestViewController);
            }

            public override UITableViewCell GetCell(UITableView tableView, NSIndexPath indexPath)
            {
                UITableViewCell tableCell = null;
                switch (indexPath.Row)
                {
                    case 0:
                        {
                            tableCell = tableView.DequeueReusableCell("CheckBoxUITableViewCell");
                            tableCell.SelectionStyle = UITableViewCellSelectionStyle.None;
                            tableCell.Tag = 0;
                            break;
                        }
                    case 1:
                        {
                            tableCell = tableView.DequeueReusableCell("CheckBoxUITableViewCell");
                            tableCell.SelectionStyle = UITableViewCellSelectionStyle.None;

                            if (tableCell is CheckBoxUITableViewCell checkBoxTableCell)
                                checkBoxTableCell.CheckBoxLabel.Text = "Location From Map";

                            tableCell.Tag = 1;
                            break;
                        }
                    default:
                        {
                            break;
                        }
                }

                return tableCell;
            }

            public override nint RowsInSection(UITableView tableview, nint section)
            {
                return 2;
            }

            public override void RowSelected(UITableView tableView, NSIndexPath indexPath)
            {
                this.WeakTransferRequestViewController.TryGetTarget(out TransferRequestViewController transferRequestViewController);
                transferRequestViewController?.HandleCheckBoxSelected(indexPath.Row);
            }
        }

        #endregion

        private class CollectionViewButtonClickListener : IOnClickListener
        {
            private WeakReference<TransferRequestViewController> weakTransferRequestViewController;
            public CollectionViewButtonClickListener(TransferRequestViewController transferRequestViewController)
            {
                this.weakTransferRequestViewController = new WeakReference<TransferRequestViewController>(transferRequestViewController);
            }
            public void OnClick(object input)
            {
                this.weakTransferRequestViewController.TryGetTarget(out var transferRequestViewController);
                transferRequestViewController?.OnButtonClicked();
            }
        }

        private class TransferRequestInProgressAlertClickListener : IOnClickListener
        {
            private WeakReference<TransferRequestViewController> WeakTransferRequestViewController;

            public TransferRequestInProgressAlertClickListener(TransferRequestViewController transferRequestViewController)
            {
                this.WeakTransferRequestViewController = new WeakReference<TransferRequestViewController>(transferRequestViewController);
            }

            public void OnClick(object input)
            {
                this.WeakTransferRequestViewController.TryGetTarget(out TransferRequestViewController transferRequestViewController);
                transferRequestViewController?.HandleTransferRequestInProgressFound();
            }
        }

        private class TransferAlertDialogClickListener : IOnClickListener
        {
            private WeakReference<TransferRequestViewController> WeakTransferRequestViewController;
            private Enums.TransferRequestStatus Action;

            public TransferAlertDialogClickListener(TransferRequestViewController transferRequestViewController, Enums.TransferRequestStatus action)
            {
                this.WeakTransferRequestViewController = new WeakReference<TransferRequestViewController>(transferRequestViewController);
                this.Action = action;
            }

            public void OnClick(object input)
            {
                this.WeakTransferRequestViewController.TryGetTarget(out TransferRequestViewController transferRequestViewController);
                transferRequestViewController?.HandleTransferRequestDialogSelection(this.Action);
            }
        }

        private class TransferRequestMapViewDelegate : MKMapViewDelegate
        {
            private string pId = "PinAnnotation";
            private string mId = "MarkerAnnotation";

            private WeakReference<TransferRequestViewController> WeakTransferRequestViewController;

            public bool EventsEnabled { get; set; }

            public TransferRequestMapViewDelegate(TransferRequestViewController transferRequestViewController)
            {
                this.WeakTransferRequestViewController = new WeakReference<TransferRequestViewController>(transferRequestViewController);
                this.EventsEnabled = true;
            }

            [Export("mapView:rendererForOverlay:")]
            public override MKOverlayRenderer OverlayRenderer(MKMapView mapView, IMKOverlay overlay)
            {
                if (overlay is MKPolyline route)
                {
                    var renderer = new MKPolylineRenderer(route) { StrokeColor = UIColor.Black };
                    return renderer;
                }

                return null;
            }

            [Export("mapView:regionWillChangeAnimated:")]
            public override void RegionWillChange(MKMapView mapView, bool animated)
            {
                if (!EventsEnabled)
                    return;

                this.WeakTransferRequestViewController.TryGetTarget(out TransferRequestViewController transferRequestViewController);
                transferRequestViewController?.HandleMapScrollStarted();
            }

            [Export("mapView:regionDidChangeAnimated:")]
            public override void RegionChanged(MKMapView mapView, bool animated)
            {
                if (!EventsEnabled)
                    return;

                this.WeakTransferRequestViewController.TryGetTarget(out TransferRequestViewController transferRequestViewController);
                transferRequestViewController?.HandleMapScrollEnded();
            }


            [Export("mapView:viewForAnnotation:")]
            public override MKAnnotationView GetViewForAnnotation(MKMapView mapView, IMKAnnotation annotation)
            {
                if (annotation is MKUserLocation)
                    return null;

                MKAnnotationView pinView = new MKPinAnnotationView(annotation, pId);
                if (this.WeakTransferRequestViewController.TryGetTarget(out TransferRequestViewController transferReqestViewController))
                {
                    if (transferReqestViewController.CurrentMode == Enums.TransferRequestMode.PickUp)
                    {
                        pinView = new MKMarkerAnnotationView(annotation, mId);
                        (pinView as MKMarkerAnnotationView).MarkerTintColor = UIColor.FromCGColor(new CGColor(27, 49, 71));//rgb for PrimaryColor
                        (pinView as MKMarkerAnnotationView).GlyphImage = UIImage.FromBundle("PickUp");

                    }
                    else if (transferReqestViewController.CurrentMode == Enums.TransferRequestMode.Destination)
                    {
                        pinView = new MKMarkerAnnotationView(annotation, mId);
                        (pinView as MKMarkerAnnotationView).MarkerTintColor = UIColor.FromCGColor(new CGColor(27, 49, 71));//rgb for PrimaryColor
                        (pinView as MKMarkerAnnotationView).GlyphImage = UIImage.FromBundle("Destination");
                    }
                    else
                    {
                        if (annotation.GetTitle() == iOSConstants.PickUpLocation)
                        {
                            pinView = new MKMarkerAnnotationView(annotation, mId);
                            (pinView as MKMarkerAnnotationView).MarkerTintColor = UIColor.FromCGColor(new CGColor(27, 49, 71));//rgb for PrimaryColor
                            (pinView as MKMarkerAnnotationView).GlyphImage = UIImage.FromBundle("PickUp");
                        }
                        else
                        {
                            pinView = new MKMarkerAnnotationView(annotation, mId);
                            (pinView as MKMarkerAnnotationView).MarkerTintColor = UIColor.FromCGColor(new CGColor(27, 49, 71));//rgb for PrimaryColor
                            (pinView as MKMarkerAnnotationView).GlyphImage = UIImage.FromBundle("Destination");
                        }
                    }
                }

                return pinView;
            }

            [Export("mapView:didAddAnnotationViews:")]
            public override void DidAddAnnotationViews(MKMapView mapView, MKAnnotationView[] views)
            {
                if (views.Count() == 1)
                {
                    mapView.SelectAnnotation(views.First().Annotation, true);
                }
                else if (views.Count() == 2)
                {
                    var firstAnnotatinView = views[0];
                    if (firstAnnotatinView is MKMarkerAnnotationView firstMarkerAnnotationView)
                    {
                        firstMarkerAnnotationView.TitleVisibility = MKFeatureVisibility.Visible;
                    }
                    var secondAnnotatinView = views[1];
                    if (secondAnnotatinView is MKMarkerAnnotationView secondMarkerAnnotationView)
                    {
                        secondMarkerAnnotationView.TitleVisibility = MKFeatureVisibility.Visible;
                    }
                }
            }
        }
    }
}