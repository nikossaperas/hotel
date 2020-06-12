using System;

namespace Api.Helpers
{
	public static class Utils
	{
		public static DateTime GetCurrentLocalDateTime()
		{
			var gmtTime = ((new DateTimeOffset(DateTime.UtcNow)).ToUniversalTime().DateTime);
			var greeceTime = gmtTime.AddHours(3);

			return greeceTime;
		}
	}
}
