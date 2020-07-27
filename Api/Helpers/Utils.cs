using System;

namespace Api.Helpers
{
	public static class Utils
	{
		public static DateTime GetCurrentLocalDateTime()
		{
			TimeZoneInfo tzi = GetLocalTimeZoneInfo();
			DateTime greeceTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tzi); // convert from utc to local
			
			return greeceTime;
		}

		public static TimeZoneInfo GetLocalTimeZoneInfo()
		{
			return TimeZoneInfo.FindSystemTimeZoneById("GTB Standard Time");
		}
	}
}
