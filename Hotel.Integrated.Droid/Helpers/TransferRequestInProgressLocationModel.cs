using System;
using Android.Locations;

namespace Hotel.Integrated.Droid.Helpers
{
	public class TransferRequestInProgressLocationModel
	{
		public DateTime LatestUpdate { get; set; }

		public Location LatestLocation { get; set; }
	}
}