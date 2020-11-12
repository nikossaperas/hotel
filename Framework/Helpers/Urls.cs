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
	}
}
