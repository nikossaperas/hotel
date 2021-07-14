namespace Framework.Models
{
	public class HotelShopConfiguration
	{
		public bool HotelShopEnabled {get;set;}

		public HotelShopConfiguration Clone()
		{
			return new HotelShopConfiguration{HotelShopEnabled = this.HotelShopEnabled};
		}
	}
}
