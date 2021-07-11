using System.Collections.Generic;

namespace Framework.Models
{
	public class HotelShopProducts
	{
		public List<HotelShopProductCategory> ProductCategories {get;set;}
	}
	
	public class HotelShopProduct
	{
		public string Id {get;set;}
		public string Title {get;set;}
		public string Price {get;set;}
		public string ImageName {get;set;}
		public string CategoryId {get;set;}
	}

	public class HotelShopProductCategory
	{
		public string CategoryName {get;set;}
		public string Id {get;set;}

		public List<HotelShopProduct> Products {get;set;}
	}
}
