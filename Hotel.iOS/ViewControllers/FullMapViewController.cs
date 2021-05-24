using System;
using CoreLocation;
using Framework.Common;
using Hotel.iOS.Helpers;
using MapKit;
using Microsoft.AppCenter.Analytics;
using UIKit;

namespace Hotel.iOS
{
    public partial class FullMapViewController : AbstractViewController
    {
	    private MKMapView _mapView;

		public FullMapViewController (IntPtr handle) : base (handle)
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
            if (this.NavigationController.NavigationBar.TopItem != null)
            {
                this.NavigationController.NavigationBar.TopItem.Title = "Back";
            }

            BindSubscriptions();
            InitFlow();
        }

        public override void ViewWillDisappear(bool animated)
        {
	        base.ViewWillDisappear(animated);
	        DisposeSubscriptions();
        }

        public override void BindSubscriptions()
        {
	        base.BindSubscriptions();
        }

        public override void DisposeSubscriptions()
        {
	        this._mapView?.Dispose();
            this._mapView = null;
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
	        DisposeSubscriptions();
	        base.DeActivated();
        }

        private void Initialize()
        {

        }

        private void InitFlow()
        {
	        _mapView = new MKMapView(UIScreen.MainScreen.Bounds)
	        {
		        MapType = MKMapType.Standard, ZoomEnabled = true, ScrollEnabled = true, ShowsUserLocation = false
	        };
	        _mapView.SetRegion(new MKCoordinateRegion(new CLLocationCoordinate2D { Latitude = Constants.HotelLatitude, Longitude = Constants.HotelLongitude }, new MKCoordinateSpan(0.1, 0.1)), animated: false);
			_mapView.Delegate = new MapPinDelegate();

			// add an annotation
			_mapView.AddAnnotations(new MKPointAnnotation()
	        {
		        Title = Constants.HotelName,
		        Coordinate = new CLLocationCoordinate2D(Constants.HotelLatitude, Constants.HotelLongitude)
	        });

			View = _mapView;
		}

        protected override void Dispose(bool disposing)
        {
            //Analytics.TrackEvent($"Disposing {iOSUtils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")} :" + nameof(FullMapViewController));
            base.Dispose(disposing);
        }
    }
}