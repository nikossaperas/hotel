using System;
using System.Linq;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using Hotel.iOS.Helpers;
using MapKit;
using UIKit;
using Xamarin.Essentials;
using CoreLocation;
using Framework.Common;

namespace Hotel.iOS
{
	public partial class MapTableViewCell : AbstractTableViewCell
    {
		private IDisposable _goToFullMapClickObservable;
		private IDisposable _openMapAppClickObservable;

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
            mapView.SetRegion(new MKCoordinateRegion(new CLLocationCoordinate2D { Latitude = iOSConstants.IlianthosHousesLatitude, Longitude = iOSConstants.IlianthosHousesLongitude }, new MKCoordinateSpan(0.1, 0.1)), animated: false);
            mapView.Delegate = new MapPinDelegate();

			// add an annotation
			mapView.AddAnnotations(new MKPointAnnotation()
			{
				Title = Constants.HotelName,
				Coordinate = new CLLocationCoordinate2D(iOSConstants.IlianthosHousesLatitude, iOSConstants.IlianthosHousesLongitude)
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
			this._goToFullMapClickObservable?.Dispose();
			this._goToFullMapClickObservable = null;
			this._openMapAppClickObservable?.Dispose();
			this._openMapAppClickObservable = null;

			base.DisposeSubscriptions();
        }

		public override void BindSubscriptions()
		{
			this._goToFullMapClickObservable = this._goToFullMapClickObservable ?? Observable.FromEventPattern(
				  handler => this.FullMapButton.TouchUpInside += handler,
				  handler => this.FullMapButton.TouchUpInside -= handler)
			  .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(iOSConstants.ThrottleMillisecondsSecondsDuration)))
			  .SelectMany(x => x.Take(1))
			  .SubscribeOn(TaskPoolScheduler.Default)
			  .ObserveOn(SynchronizationContext.Current)
			  .Subscribe(onNext: (obj) =>
			  {
				  if (!((UIApplication.SharedApplication.Delegate as AppDelegate)?.Window?.RootViewController is MainController mainController))
					  return;

				  var homeUiNavigationController = mainController.ViewControllers.ToList().FirstOrDefault(controller => controller.Title == iOSEnums.NavigationControllers.HomeUINavigationController.ToString());
				  var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.FullMapViewController.ToString());
				  (homeUiNavigationController as UINavigationController)?.PushViewController(targetViewController, true);

			  });

			this._openMapAppClickObservable = this._openMapAppClickObservable ?? Observable.FromEventPattern(
					handler => this.OpenMapAppButton.TouchUpInside += handler,
					handler => this.OpenMapAppButton.TouchUpInside -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(iOSConstants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.Select(x => Observable.FromAsync(async () =>
				{
					await Map.OpenAsync(latitude: iOSConstants.IlianthosHousesLatitude, longitude: iOSConstants.IlianthosHousesLongitude, options: new MapLaunchOptions { Name = Constants.HotelName, NavigationMode = NavigationMode.Driving });
				}))
				.Concat()
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe();

            base.BindSubscriptions();
        }
	}
}