namespace Framework.Helpers
{
	public static class Urls
	{
		public static string GetBasicServiceStatusUpdateUrl(string serviceName,string updateItemKey,string newStatus,string installationId)
		{
			return $"https://{Utils.ApplicationDomain}/UpdateStatus/BasicService/{serviceName}Requests/{updateItemKey}/{newStatus}/{installationId}";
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
	}
}
