using System;
using Xamarin.Essentials;

namespace IlianthosHouses.Models
{
	public class TransferRequestInProgressLocationModel
	{
		public DateTime LatestUpdate { get; set; }

		public Location LatestLocation { get; set; }
	}
}