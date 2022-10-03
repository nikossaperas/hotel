using System;
using Android.Locations;

namespace Hotel.Droid.Helpers
{
	public class TransferRequestInProgressLocationModel
	{
		public DateTime LatestUpdate { get; set; }

		public Location LatestLocation { get; set; }
	}
}