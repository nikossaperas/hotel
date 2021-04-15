using System;
using System.Globalization;
using System.Threading.Tasks;
using Foundation;
using Framework.Common;
using MapKit;
using UIKit;
using Xamarin.Essentials;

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

    public static class Common
    {
	//	public static async Task<bool> ValidReservation()
	//	{
	//		var serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
	//		var firebaseUserEmail = await SecureStorage.GetAsync("FirebaseUserEmail");
	//		var firebaseUserPassword = await SecureStorage.GetAsync("FirebaseUserPassword");
	//		var stripePublicToken = await SecureStorage.GetAsync("StripePublicToken");
	//		var checkinDate = await SecureStorage.GetAsync("CheckinDate");
	//		var checkoutDate = await SecureStorage.GetAsync("CheckoutDate");
	//		var reservationCode = await SecureStorage.GetAsync("ReservationCode");
	//		var roomNumber = await SecureStorage.GetAsync("RoomNumber");

	//		if (!string.IsNullOrWhiteSpace(serverAPIToken) &&
	//			!string.IsNullOrWhiteSpace(firebaseUserEmail) &&
	//			!string.IsNullOrWhiteSpace(firebaseUserPassword) &&
	//			!string.IsNullOrWhiteSpace(stripePublicToken) &&
	//			!string.IsNullOrWhiteSpace(checkinDate) &&
	//			!string.IsNullOrWhiteSpace(checkoutDate) &&
	//			!string.IsNullOrWhiteSpace(reservationCode) &&
	//			!string.IsNullOrWhiteSpace(roomNumber))
	//		{
	//			return true;
	//		}

	//		return false;
	//	}

	//	public static async Task<bool> HasReservationExpired()
	//	{
	//		var checkoutDateString = await SecureStorage.GetAsync("CheckoutDate");
	//		if (string.IsNullOrWhiteSpace(checkoutDateString))
	//			return false;

	//		if (DateTime.TryParseExact(checkoutDateString, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime checkoutDate))
	//		{
	//			var greeceTime = iOSUtils.GetCurrentLocalDateTime();
	//			return greeceTime > checkoutDate.Date.AddHours(12);//Checkout is suppose to happen at 12 noon
	//		}

	//		return false;
	//	}

	//	public static async Task LogOut()
 //       {
	//		await SecureStorage.SetAsync("ServerAPIToken",string.Empty);
	//		await SecureStorage.SetAsync("FirebaseUserEmail",string.Empty);
	//		await SecureStorage.SetAsync("FirebaseUserPassword",string.Empty);
	//		await SecureStorage.SetAsync("StripePublicToken",string.Empty);
	//		await SecureStorage.SetAsync("CheckinDate",string.Empty);
	//		await SecureStorage.SetAsync("CheckoutDate",string.Empty);
	//		await SecureStorage.SetAsync("ReservationCode",string.Empty);
	//	}

        public static string GetUserIdentifier(string roomNumber, string email)
        {
			var userIdentifier = !string.IsNullOrEmpty(roomNumber)
					? $"Room Number:{roomNumber} {(string.IsNullOrEmpty(email) ? "" : $" ({email})")}"
				: $"Email: {email}";

			return userIdentifier;
		}
	} 
}