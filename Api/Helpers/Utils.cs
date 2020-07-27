using System;

namespace Api.Helpers
{
	public static class Utils
	{
		public static DateTime GetCurrentLocalDateTime()
		{
			TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("GTB Standard Time");
			DateTime greeceTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tzi); // convert from utc to local
			
			return greeceTime;
		}
	}
}
