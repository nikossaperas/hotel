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
			return "http://ilianthoshouses.com/InfoItems/{infoOptionType}?type=json";
		}
	}
}
