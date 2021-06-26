using Framework.Models;
using Hotel.Droid.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace Hotel.Droid.Services
{
	public class SunbedRequestBasket : ISunbedRequestBasket
	{
		private List<SunbedRequest> Basket { get; set; }
		public SunbedRequestBasket()
		{
			this.Basket = new List<SunbedRequest>();
		}

		public void AddSunbedRequest(SunbedRequest sunbedRequest)
		{
			var existingSunbedRequest = this.Basket.FirstOrDefault(r => r.SunbedNumber == sunbedRequest.SunbedNumber && r.TimeInterval == sunbedRequest.TimeInterval);
			if (existingSunbedRequest == null)
			{
				this.Basket.Add(sunbedRequest);
			}
		}

		public void RemoveSunbedRequest(SunbedRequest sunbedRequest)
		{
			var existingSunbedRequest = this.Basket.FirstOrDefault(r => r.SunbedNumber == sunbedRequest.SunbedNumber && r.TimeInterval == sunbedRequest.TimeInterval);
			if (existingSunbedRequest != null)
			{
				this.Basket.Remove(existingSunbedRequest);
			}
		}

		public void ClearBasket()
		{
			this.Basket.Clear();
		}
	}
}