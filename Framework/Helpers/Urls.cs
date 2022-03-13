using Framework.Common;

namespace Framework.Helpers
{
	public static class Urls
	{
		//TODO:Add query string
		public static string GetHotelConfiguration()
		{
			return $"https://{Constants.ApplicationDomain}/HotelConfiguration/GetConfiguration";
		}

		//TODO:Add query string
		public static string GetBasicServiceStatusUpdateUrl(string serviceType, string updateItemKey, string newStatus, string partnerInstallationId = null)
		{
			return $"https://{Constants.ApplicationDomain}/UpdateStatus/BasicService/{serviceType}/{updateItemKey}/{newStatus}/{partnerInstallationId ?? "NaN"}";
		}

		//TODO:Add query string
		public static string GetTransferRequestStatusUpdateUrl(string updateItemKey, string newStatus, string partnerInstallationId = null)
		{
			return $"https://{Constants.ApplicationDomain}/UpdateStatus/TransferRequest/{updateItemKey}/{newStatus}/{partnerInstallationId ?? "NaN"}";
		}	

		//TODO:Add query string
		public static string GetMealRequestStatusUpdateUrl(string updateItemKey, string newStatus, string partnerInstallationId = null)
		{
			return $"https://{Constants.ApplicationDomain}/UpdateStatus/MealRequest/{updateItemKey}/{newStatus}/{partnerInstallationId ?? "NaN"}";
		}

		//TODO:Add query string
		public static string GetWineRequestStatusUpdateUrl(string updateItemKey, string newStatus, string partnerInstallationId = null)
		{
			return $"https://{Constants.ApplicationDomain}/UpdateStatus/WineRequest/{updateItemKey}/{newStatus}/{partnerInstallationId ?? "NaN"}";
		}

		//TODO:Add query string
		public static string GetBreakfastRequestStatusUpdateUrl(string updateItemKey, string newStatus, string partnerInstallationId = null)
		{
			return $"https://{Constants.ApplicationDomain}/UpdateStatus/BreakfastRequest/{updateItemKey}/{newStatus}/{partnerInstallationId ?? "NaN"}";
		}

		//TODO:Add query string
		public static string GetChargeTheRoomUrl(string serviceType, string requestKey)
		{
			return $"https://{Constants.ApplicationDomain}/ChargeTheRoom/{requestKey}/{serviceType}";
		}

		//TODO:Add query string
		public static string GetInfosUrl(string infoOptionType)
		{
			return $"https://{Constants.ApplicationDomain}/InfoItems/{infoOptionType}?type=json";
		}

		//TODO:Add query string
		public static string GetSendMealRequestNotificationToPartnerUrl(string key)
		{
			return $"https://{Constants.ApplicationDomain}/Notifications/SendMealRequestNotificationToPartners/{key}";
		}

		//TODO:Add query string
		public static string GetSendWineRequestNotificationToPartnerUrl(string key)
		{
			return $"https://{Constants.ApplicationDomain}/Notifications/SendWineRequestNotificationToPartners/{key}";
		}

		//TODO:Add query string
		public static string GetSubmitPaymentUrl(string requestKey, string requestType, string installationId, string paymentId)
		{
			return $"https://{Constants.ApplicationDomain}/Checkouts/SubmitPayment/{requestKey}/{requestType}/{installationId}/{paymentId}";
		}

		public static string GetThankYouUrl()
		{
			return $"https://{Constants.ApplicationDomain}/Message/Thank%20you";
		}

		//TODO:Add query string
		public static string GetEventsUrl()
		{
			return $"https://{Constants.ApplicationDomain}/Events/All";
		}

		//TODO:Add query string
		public static string GetSendTransferRequestNotificationToPartnerUrl(string key)
		{
			return $"https://{Constants.ApplicationDomain}/Notifications/SendTransferRequestNotificationToPartners/{key}";
		}

		//TODO:Add query string
		public static string GetSendBasicServiceRequestNotificationToPartnerUrl(string serviceType, string key)
		{
			return $"https://{Constants.ApplicationDomain}/Notifications/SendBasicServiceRequestToPartners/{serviceType}/{key}";
		}

		public static string GetMapsRoutePointsUrl(string lat1, string lon1, string lat2, string lon2)
		{
			return "https://maps.googleapis.com/maps/api/directions/json?origin=" + lat1 + "," + lon1 + "&destination=" + lat2 + "," + lon2 + "&sensor=false&units=metric" + "&key=AIzaSyC-2eHkzTsaLlv8NN5GAOJKon375onGJg8";
		}

		public static string GetHouseImageUrl(string imageName, int quality, int width, int height)
		{
			return $"https://{Constants.ApplicationDomain}/HouseImages/{imageName}/{quality}/{width}/{height}";
		}
		
		public static string GetThingsToDoImageUrl(string imageName)
		{
			return $"https://{Constants.ApplicationDomain}/ThingsToDoItemsImages/{imageName}";
		}

		public static string GetWeatherNotificationImageUrl()
		{
			return $"https://{Constants.ApplicationDomain}/Images/General/PlatformSelector_Small.jpg";
		}

		//TODO:Add query string
		public static string GetMealMenuUrl()
		{
			return $"https://{Constants.ApplicationDomain}/GetMealMenu";
		}

		//TODO:Add query string
		public static string GetBreakfastMenuUrl()
		{
			return $"https://{Constants.ApplicationDomain}/GetBreakfastMenu";
		}

		//TODO:Add query string
		public static string GetHotelShopProductsUrl()
		{
			return $"https://{Constants.ApplicationDomain}/GetHotelShopProducts";
		}

		//TODO:Add query string
		public static string GetBarProductsUrl()
		{
			return $"https://{Constants.ApplicationDomain}/GetBarProducts";
		}

		public static string GetPostMealMenuUrl()
		{
			return $"https://{Constants.ApplicationDomain}/PostMealMenu";
		}

		public static string GetPostBreakfastMenuUrl()
		{
			return $"https://{Constants.ApplicationDomain}/PostBreakfastMenu";
		}

		public static string GetPostBarMenuUrl()
		{
			return $"https://{Constants.ApplicationDomain}/PostBarMenu";
		}

		public static string GetPostBarMenuItemUrl()
		{
			return $"https://{Constants.ApplicationDomain}/AddBarMenuItem";
		}

		public static string GetPostBreakfastMenuItemUrl()
		{
			return $"https://{Constants.ApplicationDomain}/AddBreakfastMenuItem";
		}

		public static string GetPostBreakfastCategoryPhotoUrl()
		{
			return $"https://{Constants.ApplicationDomain}/AddBreakfastCategoryPhoto";
		}

		public static string GetPostBreakfastMenuCategoriesUrl()
		{
			return $"https://{Constants.ApplicationDomain}/UpdateBreakfastMenuCategories";
		}

		public static string GetPostMealMenuItemUrl()
		{
			return $"https://{Constants.ApplicationDomain}/AddMealMenuItem";
		}

		public static string GetPostMealMenuCategoriesUrl()
		{
			return $"https://{Constants.ApplicationDomain}/UpdateMealMenuCategories";
		}

		public static string GetInfoItemImageUrl(string imageName)
		{
			return $"https://{Constants.ApplicationDomain}/InfoItemsImages/{imageName}";
		}

		//TODO:Add query string
		public static string GetVerifyPartnerUrl(string partnerCode, string installationId)
		{
			return $"https://{Constants.ApplicationDomain}/VerifyPartner/{partnerCode}/{installationId}";
		}

		//TODO:Add query string
		public static string GetVerifyReservationUrl(string reservationId, string installationId)
		{
			return $"https://{Constants.ApplicationDomain}/Reservations/VerifyReservation/{reservationId}/{installationId}";
		}

		public static string GetEventsImageUrl(string imageName)
		{
			return $"https://{Constants.ApplicationDomain}/EventsImages/{imageName}";
		}

		public static string GetBreakfastImageUrl(string imageName, int width, int height)
		{
			return $"https://{Constants.ApplicationDomain}/BreakfastImages/{imageName}/{width}/{height}";
		}

		public static string GetHotelShopProductImageUrl(string imageName, int width, int height)
		{
			return $"https://{Constants.ApplicationDomain}/HotelShopProductImages/{imageName}/{width}/{height}";
		}

		public static string GetBarProductImageUrl(string imageName, int width, int height)
		{
			return $"https://{Constants.ApplicationDomain}/BarProductImages/{imageName}/{width}/{height}";
		}

		public static string GetMealImageUrl(string imageName, int width, int height)
		{
			return $"https://{Constants.ApplicationDomain}/MealImages/{imageName}/{width}/{height}";
		}

		//TODO:Add query string
		public static string GetEventUrl(string notificationId)
		{
			return $"http://{Constants.ApplicationDomain}/Events/{notificationId}";
		}

		public static string GetAzureNotificationHubUrl()
		{
			return "Endpoint=sb://rthotel.servicebus.windows.net/;SharedAccessKeyName=DefaultListenSharedAccessSignature;SharedAccessKey=2ZveGFaCSyo19jdnssibr5h4ox/reVFJ3Cy6FDmsQyo=";
		}

		public static string GetPostBreakfastRequestUrl()
		{
			return $"https://{Constants.ApplicationDomain}/SubmitBreakfastRequest";
		}

		public static string GetPostSunbedRequestsUrl()
		{
			return $"https://{Constants.ApplicationDomain}/SubmitSunbedRequests";
		}	

		public static string GetPostECheckInDataUrl()
		{
			return $"https://{Constants.ApplicationDomain}/StoreECheckInData";			 
		}

		//TODO:Add query string
		public static string GetHasCustomerECheckedInUrl(string reservationCode)
		{
			return $"https://{Constants.ApplicationDomain}/HasCustomerECheckedIn/{reservationCode}";
		}

		public static string GetPostComplaintUrl()
		{
			return $"https://{Constants.ApplicationDomain}/NewComplaint";
		}
		
		//TODO:Add query string
		public static string GetAllComplaintsUrl()
		{
			return $"https://{Constants.ApplicationDomain}/Complaints/All";
		}

	    public static string GetPostRespondToCompaintUrl()
		{	 
			return $"https://{Constants.ApplicationDomain}/RespondToComplaint";
		}

		//TODO:Add query string
		public static string GetCurrentReservationsForRoomNumberUrl(string roomNumber)
		{
			return $"https://{Constants.ApplicationDomain}/Reservations/GetCurrentReservationsForRoomNumber/{roomNumber}";
		}

		//TODO:Add query string
		public static string GetAllReservationsForRoomNumberUrl(string roomNumber)
		{
			return $"https://{Constants.ApplicationDomain}/Reservations/GetAllReservationsForRoomNumber/{roomNumber}";
		}

		//TODO:Add query string
		public static string GetEcheckInDocumentsUrl(string reservationCode)
		{
			return $"https://{Constants.ApplicationDomain}/GetECheckInData/{reservationCode}";			
		}

		//TODO:Add query string
		public static string GetDeleteECheckInData(string reservationCode)
		{			 
			return $"https://{Constants.ApplicationDomain}/DeleteECheckInData/{reservationCode}";
		}
	}
}
