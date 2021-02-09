using System;
using Xamarin.Essentials;

namespace Hotel.iOS.Models
{
	public class TransferRequestInProgressLocationModel
	{
		public DateTime LatestUpdate { get; set; }

		public Location LatestLocation { get; set; }
	}
}