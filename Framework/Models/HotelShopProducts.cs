using System.Collections.Generic;
using System.Linq;

namespace Framework.Models
{
	public class HotelShopProducts
	{
		public List<HotelShopProductCategory> ProductCategories { get; set; }

		public HotelShopProducts Clone()
		{
			var hotelShopProductsClone = new HotelShopProducts();

			hotelShopProductsClone.ProductCategories = new List<HotelShopProductCategory>();
			hotelShopProductsClone.ProductCategories.AddRange(this.ProductCategories.Select(c => c.Clone()));

			return hotelShopProductsClone;
		}
	}

	public class HotelShopProduct
	{
		public string Id { get; set; }
		public string Title { get; set; }
		public string Price { get; set; }
		public string Image { get; set; }
		public string CategoryId { get; set; }
		public bool IsAvailable { get; set; }

		public HotelShopProduct Clone()
		{
			HotelShopProduct hotelShopProductClone = new HotelShopProduct();

			hotelShopProductClone.Id = this.Id;
			hotelShopProductClone.Title = this.Title;
			hotelShopProductClone.Price = this.Price;
			hotelShopProductClone.Image = this.Image;
			hotelShopProductClone.CategoryId = this.CategoryId;
			hotelShopProductClone.IsAvailable = this.IsAvailable;

			return hotelShopProductClone;
		}
	}

	public class HotelShopProductCategory
	{
		public string CategoryName { get; set; }
		public string Id { get; set; }

		public int Index { get; set; }

		public List<HotelShopProduct> Products { get; set; }

		public HotelShopProductCategory Clone()
		{
			HotelShopProductCategory hotelShopProductCategoryClone = new HotelShopProductCategory();
			hotelShopProductCategoryClone.CategoryName = this.CategoryName;
			hotelShopProductCategoryClone.Id = this.Id;
			hotelShopProductCategoryClone.Index = this.Index;

			hotelShopProductCategoryClone.Products = new List<HotelShopProduct>();
			hotelShopProductCategoryClone.Products.AddRange(this.Products.Select(p => p.Clone()));

			return hotelShopProductCategoryClone;
		}
	}

	public class HotelShopBasketProduct : HotelShopProduct
	{
		public HotelShopBasketProduct(HotelShopProduct hotelShopProduct)
		{
			this.Id = hotelShopProduct.Id;
			this.Title = hotelShopProduct.Title;
			this.Price = hotelShopProduct.Price;
			this.Image = hotelShopProduct.Image;
			this.CategoryId = hotelShopProduct.CategoryId;
			this.IsAvailable = hotelShopProduct.IsAvailable;

			this.Quantity = 1;
		}

		public int Quantity { get; set; }
	}
}
