using System;
namespace Framework.Models
{
	public class TransferRequestCostRequest
	{
        public double FromLat { get; set; }
        public double FromLng { get; set; }
        public double ToLat { get; set; }
        public double ToLng { get; set; }
        public int Passengers { get; set; }
        public int Laguage { get; set; }
    }
}

