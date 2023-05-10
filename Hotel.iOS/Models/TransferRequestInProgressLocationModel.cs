using System;
using Microsoft.Maui.Devices.Sensors;

namespace Hotel.iOS.Models
{
	public class TransferRequestInProgressLocationModel
	{
		public DateTime LatestUpdate { get; set; }

		public Location LatestLocation { get; set; }
	}
}