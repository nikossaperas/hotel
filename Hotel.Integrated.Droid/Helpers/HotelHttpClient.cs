using System;

namespace Hotel.Integrated.Droid.Helpers
{
	public class HotelHttpClient : System.Net.Http.HttpClient
	{
		public HotelHttpClient(Xamarin.Android.Net.AndroidMessageHandler clientHandler)
			: base(clientHandler)
		{
			//5 minutes timeout
			this.Timeout = new TimeSpan(0, 5, 0);
		}
	}
}