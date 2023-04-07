using System;
using System.Collections.Generic;
using CoreGraphics;
using CoreLocation;
using Foundation;
using Framework.Common;
using Hotel.iOS.Helpers;
using MapKit;
using Microsoft.AppCenter.Analytics;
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

            this.NavigationController.NavigationBar.Hidden = true;
           
            BindSubscriptions();
            InitFlow();
        }

        public override void ViewWillDisappear(bool animated)
        {
            DisposeSubscriptions();
            base.ViewWillDisappear(animated);            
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
                MapType = MKMapType.Standard,
                ZoomEnabled = true,
                ScrollEnabled = true,
                ShowsUserLocation = false
            };
            _mapView.SetRegion(new MKCoordinateRegion(new CLLocationCoordinate2D { Latitude = Constants.HotelLatitude, Longitude = Constants.HotelLongitude }, new MKCoordinateSpan(0.1, 0.1)), animated: false);
            _mapView.Delegate = new MapViewDelegate();
            
            var annotations = new List<IMKAnnotation>();

            //Hotel
            annotations.Add(new MKPointAnnotation()
            {
                Title = Constants.HotelName,
                Coordinate = new CLLocationCoordinate2D(Constants.HotelLatitude, Constants.HotelLongitude)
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

            //Georgias Garden
            annotations.Add(new MKPointAnnotation()
            {
	            Title = "Georgias Garden",
	            Coordinate = new CLLocationCoordinate2D(37.446206, 25.328396)
            });

            //Odos Araxame
            annotations.Add(new MKPointAnnotation()
            {
	            Title = "Odos Araxame",
	            Coordinate = new CLLocationCoordinate2D(37.447582, 25.391094)
            });

            //Tsaf
            annotations.Add(new MKPointAnnotation()
            {
	            Title = "Tsaf",
	            Coordinate = new CLLocationCoordinate2D(37.447258, 25.391016)
            });

            //Limnios Tavern
            annotations.Add(new MKPointAnnotation()
            {
	            Title = "Limnios Tavern",
	            Coordinate = new CLLocationCoordinate2D(37.470111, 25.320647)
            });

            //Baboulas
            annotations.Add(new MKPointAnnotation()
            {
	            Title = "Baboulas Tavern",
	            Coordinate = new CLLocationCoordinate2D(37.449545, 25.329542)
            });

            //Obati
            annotations.Add(new MKPointAnnotation()
            {
	            Title = "Obati",
	            Coordinate = new CLLocationCoordinate2D(37.427586, 25.333433)
            });

            //Dangelo
            annotations.Add(new MKPointAnnotation()
            {
                Title = "Dangelo",
                Coordinate = new CLLocationCoordinate2D(37.443592, 25.327176)
            });

            //Casa Di giorgio
            annotations.Add(new MKPointAnnotation()
            {
                Title = "Casa Di giorgio",
                Coordinate = new CLLocationCoordinate2D(37.445599, 25.326966)
            });

            //Tokyo Joe
            annotations.Add(new MKPointAnnotation()
            {
                Title = "Tokyo Joe",
                Coordinate = new CLLocationCoordinate2D(37.434233, 25.331670)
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

            //Milos Boni
            annotations.Add(new MKPointAnnotation()
            {
                Title = "Boni's Windmill",
                Coordinate = new CLLocationCoordinate2D(37.446599, 25.330886)
            });

            //Maritime Museum of Mykonos
            annotations.Add(new MKPointAnnotation()
            {
	            Title = "Maritime Museum of Mykonos",
	            Coordinate = new CLLocationCoordinate2D(37.445245, 25.328406)
            });

            //Lena's House Museum
            annotations.Add(new MKPointAnnotation()
            {
	            Title = "Lena's House Museum",
	            Coordinate = new CLLocationCoordinate2D(37.445320, 25.328513)
            });

            //Souvenirs

            //T-Bar Mykonos
            annotations.Add(new MKPointAnnotation()
            {
                Title = "T-Bar Mykonos",
                Coordinate = new CLLocationCoordinate2D(37.446956, 25.328898)
            });

            //Mykonos Farmers
            annotations.Add(new MKPointAnnotation()
            {
                Title = "Mykonos Farmers",
                Coordinate = new CLLocationCoordinate2D(37.419939, 25.333186)
            });

            //Kipos Xidaki
            annotations.Add(new MKPointAnnotation()
            {
                Title = "Kipos Xidaki",
                Coordinate = new CLLocationCoordinate2D(37.417552, 25.358707)
            });

            //Beer Mikonu
            annotations.Add(new MKPointAnnotation()
            {
                Title = "Beer Mikonu",
                Coordinate = new CLLocationCoordinate2D(37.447292, 25.343607)
            });

            //Triciclo
            annotations.Add(new MKPointAnnotation()
            {
                Title = "Anapolo",
                Coordinate = new CLLocationCoordinate2D(37.447082, 25.326888)
            });

            //Anapolo
            annotations.Add(new MKPointAnnotation()
            {
	            Title = "Anapolo",
	            Coordinate = new CLLocationCoordinate2D(37.446795, 25.327655)
            });

            _mapView.AddAnnotations(annotations.ToArray());

            View = _mapView;
        }

        private class MapViewDelegate : MKMapViewDelegate
        {
            private string ThingToDoMarkerId = "ThingToDoMarkerAnnotation";
            private string HotelPinId = "HotelPinAnnotation";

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
                        view.MarkerTintColor = UIColor.FromCGColor(UIHelpers.GetPrimaryDarkColor());//rgb for PrimaryColor                        
                    }
                    pinView = clientAnnotationView;
                    pinView.CanShowCallout = true;
                }
                else
                {
                    pinView = new MKPinAnnotationView(annotation, HotelPinId);
                    ((MKPinAnnotationView)pinView).PinColor = MKPinAnnotationColor.Red;
                    pinView.CanShowCallout = true;
                }

                return pinView;
            }
        }

        protected override void Dispose(bool disposing)
        {
            //Analytics.TrackEvent($"Disposing {iOSUtils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")} :" + nameof(MapViewController));
            base.Dispose(disposing);
        }
    }   
}