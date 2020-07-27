using System;

namespace Api.Helpers
{
	public static class Utils
	{
		public static DateTime GetGreeceLocalDateTime()
		{
			TimeZoneInfo tzi = GetGreeceTimeZoneInfo();
			DateTime greeceTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tzi); // convert from utc to local
			
			return greeceTime;
		}

		public static TimeZoneInfo GetGreeceTimeZoneInfo()
		{
			return TimeZoneInfo.FindSystemTimeZoneById("GTB Standard Time");
		}
	}
}
