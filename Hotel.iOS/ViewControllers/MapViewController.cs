using System;
using System.Collections.Generic;
using CoreGraphics;
using CoreLocation;
using Foundation;
using Framework.Common;
using Hotel.iOS.Helpers;
using MapKit;
using UIKit;

namespace Hotel.iOS
{
    public partial class MapViewController : AbstractViewController
    {
        private MKMapView _mapView;

        public MapViewController (IntPtr handle) : base (handle)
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
                this.NavigationController.NavigationBar.TopItem.Title = "Selections on Map";
            }

            BindSubscriptions();
        }

        public override void ViewDidDisappear(bool animated)
        {
            base.ViewDidDisappear(animated);
            DisposeSubscriptions();
        }

        public override void BindSubscriptions()
        {
            base.BindSubscriptions();
        }

        public override void DisposeSubscriptions()
        {
            this._mapView?.Dispose();
            base.DisposeSubscriptions();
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

        private void Initialize()
        {
            _mapView = new MKMapView(UIScreen.MainScreen.Bounds)
            {
                MapType = MKMapType.Standard,
                ZoomEnabled = true,
                ScrollEnabled = true,
                ShowsUserLocation = false
            };
            _mapView.SetRegion(new MKCoordinateRegion(new CLLocationCoordinate2D { Latitude = iOSConstants.IlianthosHousesLatitude, Longitude = iOSConstants.IlianthosHousesLongitude }, new MKCoordinateSpan(0.1, 0.1)), animated: false);
            _mapView.Delegate = new MapViewDelegate();
            
            var annotations = new List<IMKAnnotation>();

            //Ilianthos Houses
            annotations.Add(new MKPointAnnotation()
            {
                Title = Constants.HotelName,
                Coordinate = new CLLocationCoordinate2D(iOSConstants.IlianthosHousesLatitude, iOSConstants.IlianthosHousesLongitude)
            });

            //RIZES
            annotations.Add(new MKPointAnnotation()
            {
	            Title = "Rizes",
	            Coordinate = new CLLocationCoordinate2D(37.458136, 25.403504)
            });

            //Vioma
            annotations.Add(new MKPointAnnotation()
            {
	            Title = "Vioma",
	            Coordinate = new CLLocationCoordinate2D(37.459764, 25.408292)
            });

            //HorseLand
            annotations.Add(new MKPointAnnotation()
            {
	            Title = "HorseLand",
	            Coordinate = new CLLocationCoordinate2D(37.461301, 25.414359)
            });

            //Restaurants

            //Vardaris
            annotations.Add(new MKPointAnnotation()
            {
	            Title = "Vardaris",
	            Coordinate = new CLLocationCoordinate2D(37.447201, 25.391077)
            });

            //Tsaf
            annotations.Add(new MKPointAnnotation()
            {
	            Title = "Tsaf",
	            Coordinate = new CLLocationCoordinate2D(37.447258, 25.391016)
            });

            //Seven
            annotations.Add(new MKPointAnnotation()
            {
	            Title = "Seven",
	            Coordinate = new CLLocationCoordinate2D(37.447602, 25.391491)
            });

            //M-eating
            annotations.Add(new MKPointAnnotation()
            {
	            Title = "M-eating",
	            Coordinate = new CLLocationCoordinate2D(37.445988, 25.329259)
            });

            //Ma抏reio
            annotations.Add(new MKPointAnnotation()
            {
	            Title = "Ma抏reio",
	            Coordinate = new CLLocationCoordinate2D(37.445940, 25.328646)
            });

            //Appaloosa
            annotations.Add(new MKPointAnnotation()
            {
	            Title = "Appaloosa",
	            Coordinate = new CLLocationCoordinate2D(37.446503, 25.329597)
            });

            //Limnios Tavern
            annotations.Add(new MKPointAnnotation()
            {
	            Title = "Limnios Tavern",
	            Coordinate = new CLLocationCoordinate2D(37.470111, 25.320647)
            });

            //Agios Stefanos snack bar
            annotations.Add(new MKPointAnnotation()
            {
	            Title = "Agios Stefanos snack bar",
	            Coordinate = new CLLocationCoordinate2D(37.469872, 25.317678)
            });

            //Obati
            annotations.Add(new MKPointAnnotation()
            {
	            Title = "Obati",
	            Coordinate = new CLLocationCoordinate2D(37.427586, 25.333433)
            });
            
            //Oregano cook and grill
            annotations.Add(new MKPointAnnotation()
            {
                Title = "Oreagano cook and grill",               
                Coordinate = new CLLocationCoordinate2D(37.448258, 25.335495)
            });

            //Museums

            //Tourliani Monastery
            annotations.Add(new MKPointAnnotation()
            {
                Title = "Tourliani Monastery",               
                Coordinate = new CLLocationCoordinate2D(37.447609, 25.391865)
            });

            //Municipal Gallery
            annotations.Add(new MKPointAnnotation()
            {
	            Title = "Municipal Gallery",
	            Coordinate = new CLLocationCoordinate2D(37.446068, 25.327433)
            });

            //Archeological Museum of Mykonos
            annotations.Add(new MKPointAnnotation()
            {
	            Title = "Archeological Museum of Mykonos",
	            Coordinate = new CLLocationCoordinate2D(37.450010, 25.329389)
            });

            //Folklore Museum of Mykonos
            annotations.Add(new MKPointAnnotation()
            {
	            Title = "Folklore Museum of Mykonos",
	            Coordinate = new CLLocationCoordinate2D(37.447460, 25.325916)
            });

            //Maritime Museum of Mykonos
            annotations.Add(new MKPointAnnotation()
            {
	            Title = "Maritime Museum of Mykonos",
	            Coordinate = new CLLocationCoordinate2D(37.445245, 25.328406)
            });

            //Lena抯 House Museum
            annotations.Add(new MKPointAnnotation()
            {
	            Title = "Lena抯 House Museum",
	            Coordinate = new CLLocationCoordinate2D(37.445320, 25.328513)
            });

            //Souvenirs

            //Anapolo
            annotations.Add(new MKPointAnnotation()
            {
	            Title = "Anapolo",
	            Coordinate = new CLLocationCoordinate2D(37.446795, 25.327655)
            });

            //Triciclo
            annotations.Add(new MKPointAnnotation()
            {
	            Title = "Anapolo",
	            Coordinate = new CLLocationCoordinate2D(37.447082, 25.326888)
            });

            //Matsouka Sweet Shop
            annotations.Add(new MKPointAnnotation()
            {
	            Title = "Matsouka Sweet Shop",
	            Coordinate = new CLLocationCoordinate2D(37.447742, 25.343274)
            });

            //Markaras Meat
            annotations.Add(new MKPointAnnotation()
            {
	            Title = "Markaras Meat",
	            Coordinate = new CLLocationCoordinate2D(37.442548, 25.328938)
            });

            //Delos Market
            annotations.Add(new MKPointAnnotation()
            {
	            Title = "Delos Market",
	            Coordinate = new CLLocationCoordinate2D(37.447292, 25.343607)
            });

            //Beer Mikonu
            annotations.Add(new MKPointAnnotation()
            {
	            Title = "Beer Mikonu",
	            Coordinate = new CLLocationCoordinate2D(37.447292, 25.343607)
            });

            //Kipos Xidaki
            annotations.Add(new MKPointAnnotation()
            {
	            Title = "Kipos Xidaki",
	            Coordinate = new CLLocationCoordinate2D(37.417552, 25.358707)
            });

            //Mykonos Farmers
            annotations.Add(new MKPointAnnotation()
            {
	            Title = "Mykonos Farmers",
	            Coordinate = new CLLocationCoordinate2D(37.419939, 25.333186)
            });

            _mapView.AddAnnotations(annotations.ToArray());

            View = _mapView;
        }

        protected override void Dispose(bool disposing)
        {
            this._mapView?.Dispose();
            this._mapView = null;
            base.Dispose(disposing);
        }

        private class MapViewDelegate : MKMapViewDelegate
        {
            private string ThingToDoMarkerId = "ThingToDoMarkerAnnotation";
            private string IlianthosHousesPinId = "IlianthosHousesPinAnnotation";

            [Export("mapView:viewForAnnotation:")]
            public override MKAnnotationView GetViewForAnnotation(MKMapView mapView, IMKAnnotation annotation)
            {
                if (annotation is MKUserLocation)
                    return null;

                MKAnnotationView pinView;
                if (annotation.GetTitle() != Constants.HotelName)
                {
                    MKAnnotationView clientAnnotationView = mapView.DequeueReusableAnnotation(ThingToDoMarkerId) ?? new MKMarkerAnnotationView(annotation, ThingToDoMarkerId);
                    if (clientAnnotationView is MKMarkerAnnotationView view)
                    {
                        view.MarkerTintColor = UIColor.FromCGColor(new CGColor(27, 49, 71));//rgb for PrimaryColor                        
                    }
                    pinView = clientAnnotationView;
                    pinView.CanShowCallout = true;
                }
                else
                {
                    pinView = new MKPinAnnotationView(annotation, IlianthosHousesPinId);
                    ((MKPinAnnotationView)pinView).PinColor = MKPinAnnotationColor.Red;
                    pinView.CanShowCallout = true;
                }

                return pinView;
            }
        }
    }   
}