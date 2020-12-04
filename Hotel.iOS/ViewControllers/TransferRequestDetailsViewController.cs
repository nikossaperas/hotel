using CoreGraphics;
using CoreLocation;
using Foundation;
using Hotel.iOS.Helpers;
using Hotel.iOS.Models;
using MapKit;
using System;
using System.Linq;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using UIKit;
using Xamarin.Essentials;
using Hotel.iOS.Interfaces;
using Framework.Helpers;

namespace Hotel.iOS
{
    public partial class TransferRequestDetailsViewController : UIViewController
    {
        private IDisposable CloseClickObservable { get; set; }
        private TransferRequestModel TransferRequest { get; set; }
        private IOnDismissedListener DismissedListener { get; set; }
        private MKMapView MapView { get; set; }
        private MKPointAnnotation PickUpAnnotation { get; set; }
        private MKPointAnnotation DestinationAnnotation { get; set; }

        public TransferRequestDetailsViewController(IntPtr handle) : base(handle)
        {

        }

        public static TransferRequestDetailsViewController Create()
        {
            if (!(UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.TransferRequestDetailsViewController.ToString()) is TransferRequestDetailsViewController transferRequestDetailsViewController))
                return null;

            transferRequestDetailsViewController.ModalPresentationStyle = UIModalPresentationStyle.OverCurrentContext;
            transferRequestDetailsViewController.ModalTransitionStyle = UIModalTransitionStyle.CrossDissolve;
            transferRequestDetailsViewController.View.BackgroundColor = UIColor.Black.ColorWithAlpha((nfloat)0.90);

            return transferRequestDetailsViewController;
        }

        public override void ViewDidLoad()
        {
            base.ViewDidLoad();
            Initialize();
        }

        public override void ViewWillAppear(bool animated)
        {
            base.ViewWillAppear(animated);
            InitializeMap(new Location { Latitude = iOSConstants.IlianthosHousesLatitude, Longitude = iOSConstants.IlianthosHousesLongitude });
            UpdateContent();
            BindSubscriptions();
        }

        private void Initialize()
        {
            
        }

        private void UpdateContent()
        {
            this.TransferRequestDetailsPickUpLocationUILabel.Text = $"From: {this.TransferRequest.PickUpAddress}";
            this.TransferRequestDetailsDestinationLocationUILabel.Text = $"To: {this.TransferRequest.DestinationAddress}";
            this.TransferRequestDetailsRequestTimeUILabel.Text = $"Requested On: {Hotel.iOS.Helpers.Utils.GetDateFromUnixTimeMilliseconds(this.TransferRequest.RequestTime).ToString("dd/MM/yyyy HH:mm")}";
            this.TransferRequestDetailsStatusUILabel.Text = $"Status: {this.TransferRequest.Status.GetDisplayText()}";
            this.TransferRequestDetailsCostUILabel.Text = $"Total {this.TransferRequest.Total} €";
        }

        private void InitializeMap(Location location)
        {
            var existingMapView = this.TransferRequestDetailsMapUIView.Subviews.FirstOrDefault(v => v is MKMapView) as MKMapView;

            if (existingMapView != null)
            {
                existingMapView.RemoveAnnotations();
                existingMapView.Delegate = null;
            }

            var parentViewHeight = this.TransferRequestDetailsParentUIView.Bounds.Height;
            var parentViewWidth = this.TransferRequestDetailsParentUIView.Bounds.Width;
            var closeButtonWrapperViewHeight = this.TransferRequestDetailsButtonWrapperUIView.Bounds.Height;
            var labelsStackViewHeight = this.TransferRequestDetailsLabelsUIStackView.Bounds.Height;

            var mapviewWidth = parentViewWidth;
            var mapviewHeight = parentViewHeight - closeButtonWrapperViewHeight - labelsStackViewHeight;

            MapViewHeightConstraint.Constant = mapviewHeight;

            MapView = existingMapView ?? new MKMapView(new CGRect(0, 0, mapviewWidth-44, mapviewHeight));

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
                this.TransferRequestDetailsMapUIView.AddSubview(MapView);
            }

            if (!(MapView.Delegate is TransferRequestDetailsMapViewDelegate))
            {
                MapView.Delegate = new TransferRequestDetailsMapViewDelegate();
            }

            RemoveAllAnnotationsFromMap();

            AddAllAnnotationsToMap();

            this.MapView.LayoutIfNeeded();
        }

        private void AddAllAnnotationsToMap()
        {
            this.PickUpAnnotation = new MKPointAnnotation()
            {
                Title = iOSConstants.PickUpLocation,
                Coordinate = new CLLocationCoordinate2D(double.Parse(this.TransferRequest.PickUpLat), double.Parse(this.TransferRequest.PickUpLng))
            };

            this.DestinationAnnotation = new MKPointAnnotation()
            {
                Title = iOSConstants.DestinationLocation,
                Coordinate = new CLLocationCoordinate2D(double.Parse(this.TransferRequest.DestinationLat), double.Parse(this.TransferRequest.DestinationLng))
            };

            this.MapView.AddAnnotations(new IMKAnnotation[] { this.PickUpAnnotation, this.DestinationAnnotation });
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

        public void Activated()
        {
            InitializeMap(new Location { Latitude = iOSConstants.IlianthosHousesLatitude, Longitude = iOSConstants.IlianthosHousesLongitude });
            UpdateContent();
            BindSubscriptions();
        }

        private void BindSubscriptions()
        {
            this.CloseClickObservable = this.CloseClickObservable ?? Observable.FromEventPattern(
                  handler => this.TransferRequestDetailsCloseUIButton.TouchUpInside += handler,
                  handler => this.TransferRequestDetailsCloseUIButton.TouchUpInside -= handler)
              .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(iOSConstants.ThrottleMillisecondsSecondsDuration)))
              .SelectMany(x => x.Take(1))
              .SubscribeOn(TaskPoolScheduler.Default)
              .ObserveOn(SynchronizationContext.Current)
              .Subscribe(onNext: (obj) =>
              {
                  this.DismissViewController(true, null);
              });
        }

        public void DeActivated()
        {
            DisposeSubscriptions();
        }

        private void DisposeSubscriptions()
        {
            this.CloseClickObservable?.Dispose();
            this.CloseClickObservable = null;
            this.TransferRequest = null;
            this.MapView?.Dispose();
            this.MapView = null;
            this.PickUpAnnotation = null;
            this.DestinationAnnotation = null;
        }

        public override void ViewDidDisappear(bool animated)
        {
            base.ViewDidDisappear(animated);
            DisposeSubscriptions();
        }

        public void Show()
        {
            var currentNavigationController = UIHelpers.GetCurrentNavigationController();

            if (currentNavigationController == null)
                return;

            currentNavigationController.PresentViewController(this, true, null);
        }

        public void Set(TransferRequestModel transferRequestModel, IOnDismissedListener dismissedListener)
        {
            this.TransferRequest = transferRequestModel;
            this.DismissedListener = dismissedListener;
        }

        public override void DismissViewController(bool animated, Action completionHandler)
        {
            DisposeSubscriptions();
            this.DismissedListener?.OnDismissed();
            this.DismissedListener = null;
            base.DismissViewController(animated, completionHandler);
        }

        private class TransferRequestDetailsMapViewDelegate : MKMapViewDelegate
        {
            private string pId = "PinAnnotation";
            private string mId = "MarkerAnnotation";

            public TransferRequestDetailsMapViewDelegate()
            {

            }

            [Export("mapView:viewForAnnotation:")]
            public override MKAnnotationView GetViewForAnnotation(MKMapView mapView, IMKAnnotation annotation)
            {
                if (annotation is MKUserLocation)
                    return null;

                MKAnnotationView pinView = new MKPinAnnotationView(annotation, pId);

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

                return pinView;
            }

            [Export("mapView:didAddAnnotationViews:")]
            public override void DidAddAnnotationViews(MKMapView mapView, MKAnnotationView[] views)
            {
                if (views.Count() == 2)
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