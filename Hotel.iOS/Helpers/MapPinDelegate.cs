using System;
using Foundation;
using Framework.Common;
using MapKit;
using UIKit;

namespace Hotel.iOS.Helpers
{
	public class MapPinDelegate : MKMapViewDelegate
	{
		private string pId = "PinAnnotation";

		public MapPinDelegate()
		{

		}

		protected MapPinDelegate(NSObjectFlag t) : base(t)
		{

		}

		protected internal MapPinDelegate(IntPtr handle) : base(handle)
		{

		}

		public override MKAnnotationView GetViewForAnnotation(MKMapView mapView, IMKAnnotation annotation)
		{
			if (annotation is MKUserLocation)
				return null;

			MKAnnotationView pinView = (MKPinAnnotationView)mapView.DequeueReusableAnnotation(pId) ?? new MKPinAnnotationView(annotation, pId);

			((MKPinAnnotationView)pinView).PinColor = MKPinAnnotationColor.Red;
			pinView.CanShowCallout = true;

			if (annotation.GetTitle() == iOSConstants.PickUpLocation)
			{
				((MKPinAnnotationView)pinView).LeftCalloutAccessoryView = new UIImageView(UIImage.FromBundle("PickUp"));
			}
			else if (annotation.GetTitle() == iOSConstants.DestinationLocation)
			{
				((MKPinAnnotationView)pinView).LeftCalloutAccessoryView = new UIImageView(UIImage.FromBundle("Destination"));
			}
			else if (annotation.GetTitle() == Constants.HotelName)
			{
				((MKPinAnnotationView)pinView).PinColor = MKPinAnnotationColor.Green;
			}

			return pinView;
		}
	}
}
