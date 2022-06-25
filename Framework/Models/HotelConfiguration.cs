using System.Collections.Generic;

namespace Framework.Models
{
	public class HotelConfiguration
	{
		public Dictionary<string, bool> ServicesConfiguration { get; set; }
		public Dictionary<string, int?> ServicesLimitsConfiguration { get; set; }
		public List<House> RoomTypesConfiguration { get; set; }
		public SunbedsConfiguration SunbedsConfiguration { get; set; }
		public HotelShopConfiguration HotelShopConfiguration { get; set; }
		public HotelBarConfiguration HotelBarConfiguration { get; set; }
		public PaymentConfiguration PaymentConfiguration { get; set; }
	}
}
