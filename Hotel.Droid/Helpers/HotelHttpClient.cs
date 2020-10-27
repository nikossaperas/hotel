using System;

namespace Hotel.Droid.Helpers
{
	public class HotelHttpClient : System.Net.Http.HttpClient
	{
		public HotelHttpClient(Xamarin.Android.Net.AndroidClientHandler clienthandler)
			: base(clienthandler)
		{
			//5 minutes timeout
			this.Timeout = new TimeSpan(0, 5, 0);
		}
	}
}