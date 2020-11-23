namespace Framework.Helpers
{
	public static class Urls
	{
		public static string GetBasicServiceStatusUpdateUrl(string serviceName,string updateItemKey,string newStatus,string installationId)
		{
			return $"https://{Utils.ApplicationDomain}/UpdateStatus/BasicService/{serviceName}Requests/{updateItemKey}/{newStatus}/{installationId}";
		}

		public static string GetTransferRequestStatusUpdateUrl(string updateItemKey,string newStatus,string installationId)
		{
			//TODO:This URL must be UpdateStatus/TransferRequest/...
			return $"https://{Utils.ApplicationDomain}/UpdateStatus/{updateItemKey}/{newStatus}/{installationId}";
		}

		public static string GetMealRequestStatusUpdateUrl(string updateItemKey,string newStatus,string installationId)
		{
			return $"https://{Utils.ApplicationDomain}/UpdateStatus/MealRequest/{updateItemKey}/{newStatus}/{installationId}";
		}

		public static string GetInfosUrl(string infoOptionType)
		{
			return $"http://{Utils.ApplicationDomain}/InfoItems/{infoOptionType}?type=json";
		}

		public static string GetMealRequestNotificationToPartnerUrl(string key)
		{
			return $"https://{Utils.ApplicationDomain}/SendMealRequestNotificationToPartner/{key}";
		}

		public static string GetLiteralsUrl()
		{
			return $"https://{Utils.ApplicationDomain}/literals/en?type=json";
		}

		public static string GetSubmitPaymentUrl(string requestKey, string requestType, string installationId, string paymentId)
		{
			return $"https://{Utils.ApplicationDomain}/Checkouts/SubmitPayment/{requestKey}/{requestType}/{installationId}/{paymentId}";
		}

		public static string GetThankYouUrl()
		{
			return $"https://{Utils.ApplicationDomain}/Message/Thank%20you";
		}

		public static string GetEventsUrl()
		{
			return $"https://{Utils.ApplicationDomain}/Notifications/en/all?type=json";
		}

		public static string GetSendTransferRequestToPartnerUrl(string key)
		{
			return $"https://{Utils.ApplicationDomain}/SendTransferRequestNotificationToPartner/{key}";
		}

		public static string GetMapsRoutePointsUrl(string lat1,string lon1,string lat2,string lon2)
		{
			return  "https://maps.googleapis.com/maps/api/directions/json?origin=" + lat1 + "," + lon1 + "&destination=" + lat2 + "," + lon2 + "&sensor=false&units=metric" + "&key=AIzaSyC-2eHkzTsaLlv8NN5GAOJKon375onGJg8";
		}

		public static string GetHouseImageUrl(string imageName, int quality, int width, int height)
		{
			return $"https://{Utils.ApplicationDomain}/HouseImages/{imageName}/{quality}/{width}/{height}";
		}

		public static string GetThingsToDoImageUrl(string imageName)
		{
			return $"https://{Utils.ApplicationDomain}/ThingsToDoItemsImages/{imageName}";
		}

		public static string GetWeatherNotificationImageUrl()
		{
			return $"https://{Utils.ApplicationDomain}/Images/General/PlatformSelector_Small.jpg";
		}

		public static string GetMealMenuUrl()
		{
			return $"https://{Utils.ApplicationDomain}/GetMealMenu";
		}

		public static string GetPostMealMenuUrl()
		{
			return $"https://{Utils.ApplicationDomain}/PostMealMenu";
		}

		public static string GetPostMealMenuItemUrl()
		{
			return $"https://{Utils.ApplicationDomain}/AddMealMenuItem";
		}

		public static string GetInfoItemImageUrl(string imageName)
		{
			return $"https://{Utils.ApplicationDomain}/InfoItemsImages/{imageName}";
		}

		public static string GetVerifyPartnerUrl(string partnerCode, string installationId)
		{
			return $"https://{Utils.ApplicationDomain}/VerifyPartner/{partnerCode}/{installationId}";
		}

		public static string GetNotificationImageUrl(string imageName)
		{
			return $"https://{Utils.ApplicationDomain}/NotificationImages/{imageName}";
		}

		public static string GetMealImageUrl(string imageName, int quality, int width, int height)
		{
			return $"https://{Utils.ApplicationDomain}/MealImages/{imageName}/{quality}/{width}/{height}";
		}

		public static string GetNotificationUrl(string notificationId)
		{
			return $"http://{Utils.ApplicationDomain}/Notifications/en/{notificationId}?type=json";
		}
	}
}
