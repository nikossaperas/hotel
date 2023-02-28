namespace Hotel.iOS.Helpers
{
	public class iOSEnums
	{
		public enum Storyboards
		{
			Launch,
			Main
		}

		public enum Controllers
		{
			SplashViewViewController,
			MainController,
			HomeViewController,
            HouseViewController,
			ContactViewController,
			FullMapViewController,
			AmenitiesViewController,
			MykonosPopoverMenuViewController,
			AccountViewController,
			VerifyReservationViewController,
			RequestedSevicesViewController,
			ServicesViewController,
			PaymentViewController,
			PaymentMethodSelectionViewController,
			TransferInProgressViewController,
			ThingsToDoViewController,
			MapViewController,
			EventsViewController,
			TransferRequestViewController,
			MealRequestViewController,
			SunbedRequestViewController,
			HotelShopViewController,
			WineRequestViewController,
			WineRequestItemDetailsViewController,
			WineRequestBasketViewController,
			MealRequestItemViewController,
			MealRequestBasketViewController,
			CustomAlertViewController,
			NotesViewController,
            CustomWebViewController,
            EventViewController,
			InformationViewController,
			InformationItemsViewController,
			DoNotDisturbViewController,
			BreakfastRequestViewController,
			BreakfastRequestCategoryItemsViewController,
			BreakfastRequestBasketViewController,
			AmenitiesRequestViewController,
			EarlyCheckInLateCheckOutViewController,
			WhetherNotificationUIViewController,
			BaggageRequestViewController,
			MealRequestDetailsViewController,
			TransferRequestDetailsViewController,
			ServiceRequestNotificationViewController,
			BreakfastRequestDetailsViewController,
			WineRequestDetailsViewController,
			BasicNotificationViewController,
			ECheckInSignViewController,
			ECheckInTermsViewController,			
			ECheckInIdentificationDocumentViewController,
			ECheckInSubmitViewController,
			ComplaintsViewController,
            TransferRequestPopUpViewController
        }

		public enum TabItems
		{
			Home,
			Services,
			Account,
			Mykonos
		}

		public enum NavigationControllers
		{
			HomeUINavigationController,
			ServicesUINavigationController,
			AccountUINavigationController,			
			MykonosUINavigationController,
        }

		public enum StaticObjectsKeys
		{
			HouseModels
		}

        public enum Houses
        {
            Faethon = 0,
            Helios = 2,
            Anthos = 1            
        }

		public enum InfoOptions
		{
			Restaurants,
			Museums,
			Souvenirs,
			Transportation
		}

		public enum Account
        {
			VerifyReservation,
			RequestedServices
        }

		public enum SunbedRequests
        {
			Today,
			Tomorrow
        }
	}	
}