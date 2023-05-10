using System;
using System.Linq; 
using System.Reactive.Linq; 
using Hotel.iOS.Helpers;
using MapKit;
using UIKit;
using CoreLocation;
using Framework.Common;
using Microsoft.Maui.ApplicationModel;

namespace Hotel.iOS
{
	public partial class MapTableViewCell : AbstractTableViewCell
    {
		public UIView MapWrapper => MapViewWrapper;

		public UIButton FullMapButton => GoToFullMapButton;

		public UIButton OpenMapAppButton => GoToMapAppButton;

		public MapTableViewCell(IntPtr handle) : base(handle)
		{
            
        }
        
		public void InitializeMap()
		{
            var existingMapView = this.MapViewWrapper.Subviews.FirstOrDefault(v => v is MKMapView) as MKMapView;

            if (existingMapView != null)
            {
                existingMapView.RemoveAnnotations();
                existingMapView.Delegate = null;
            } 
            
			var mapView = existingMapView?? new MKMapView(new CoreGraphics.CGRect(0, 0, UIHelpers.GetStandardImageWidth(), UIHelpers.GetStandardImageHeight()));
            mapView.SetRegion(new MKCoordinateRegion(new CLLocationCoordinate2D { Latitude = Constants.HotelLatitude, Longitude = Constants.HotelLongitude }, new MKCoordinateSpan(0.1, 0.1)), animated: false);
            mapView.Delegate = new MapPinDelegate();

			// add an annotation
			mapView.AddAnnotations(new MKPointAnnotation()
			{
				Title = Constants.HotelName,
				Coordinate = new CLLocationCoordinate2D(Constants.HotelLatitude, Constants.HotelLongitude)
			});

            mapView.MapType = MKMapType.Standard;
            mapView.ZoomEnabled = false;
            mapView.UserInteractionEnabled = false;
            mapView.ScrollEnabled = false;
            mapView.ShowsUserLocation = false;

            if (existingMapView != null)
            {
                mapView.SetNeedsDisplay();
            }
            else
            {
                NSLayoutConstraint.Create(this.MapWrapper, NSLayoutAttribute.Height, NSLayoutRelation.Equal, 0, UIHelpers.GetStandardImageHeight()).Active = true;
                this.MapWrapper.AddSubview(mapView);
                this.MapWrapper.BringSubviewToFront(this.FullMapButton);
                this.MapWrapper.BringSubviewToFront(this.OpenMapAppButton);
            }
		}

		public override void DisposeSubscriptions()
		{
            this.FullMapButton.TouchUpInside -= FullMapButton_TouchUpInside;
            this.OpenMapAppButton.TouchUpInside -= OpenMapAppButton_TouchUpInside;

            base.DisposeSubscriptions();
        }

		public override void BindSubscriptions()
		{
            this.FullMapButton.TouchUpInside += FullMapButton_TouchUpInside;
            this.OpenMapAppButton.TouchUpInside += OpenMapAppButton_TouchUpInside;

            base.BindSubscriptions();
        }

        private async void OpenMapAppButton_TouchUpInside(object sender, EventArgs e)
        {
			await Map.OpenAsync(latitude: Constants.HotelLatitude, longitude: Constants.HotelLongitude, options: new MapLaunchOptions { Name = Constants.HotelName, NavigationMode = NavigationMode.Driving });
		}

        private void FullMapButton_TouchUpInside(object sender, EventArgs e)
        {
			if (!((UIApplication.SharedApplication.Delegate as AppDelegate)?.Window?.RootViewController is MainController mainController))
				return;

			var homeUiNavigationController = mainController.ViewControllers.ToList().FirstOrDefault(controller => controller.Title == iOSEnums.NavigationControllers.HomeUINavigationController.ToString());
			var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.FullMapViewController.ToString());
			(homeUiNavigationController as UINavigationController)?.PushViewController(targetViewController, true);
		}
	}
}