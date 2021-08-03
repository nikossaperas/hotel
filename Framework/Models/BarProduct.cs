using System.Collections.Generic;
using System.Linq;

namespace Framework.Models
{
	public class BarProducts
	{
		public List<BarProductCategory> ProductCategories { get; set; }

		public BarProducts Clone()
		{
			var barProductsClone = new BarProducts();

			barProductsClone.ProductCategories = new List<BarProductCategory>();
			barProductsClone.ProductCategories.AddRange(this.ProductCategories.Select(c => c.Clone()));

			return barProductsClone;
		}
	}

	public class BarProduct
	{
		public string Id { get; set; }
		public string Title { get; set; }
		public string Price { get; set; }
		public string Image { get; set; }
		public string CategoryId { get; set; }
		public bool IsAvailable { get; set; }

		public BarProduct Clone()
		{
			BarProduct barProductClone = new BarProduct();

			barProductClone.Id = this.Id;
			barProductClone.Title = this.Title;
			barProductClone.Price = this.Price;
			barProductClone.Image = this.Image;
			barProductClone.CategoryId = this.CategoryId;
			barProductClone.IsAvailable = this.IsAvailable;

			return barProductClone;
		}
	}

	public class BarProductCategory
	{
		public string CategoryName { get; set; }
		public string Id { get; set; }

		public int Index { get; set; }
	
		public List<BarProduct> Products { get; set; }	
		
		public BarProductCategory Clone()
		{
			BarProductCategory barProductCategoryClone = new BarProductCategory();
			barProductCategoryClone.CategoryName = this.CategoryName;
			barProductCategoryClone.Id = this.Id;
			barProductCategoryClone.Index = this.Index;

			barProductCategoryClone.Products = new List<BarProduct>();
			barProductCategoryClone.Products.AddRange(this.Products.Select(p => p.Clone()));

			return barProductCategoryClone;
		}
	}

	public class BarBasketProduct : BarProduct
	{
		public BarBasketProduct(BarProduct barProduct)
		{
			this.Id = barProduct.Id;
			this.Title = barProduct.Title;
			this.Price = barProduct.Price;
			this.Image = barProduct.Image;
			this.CategoryId = barProduct.CategoryId;
			this.IsAvailable = barProduct.IsAvailable;

			this.Quantity = 1;
		}

		public int Quantity { get; set; }

		public new BarBasketProduct Clone()
		{
			BarProduct barProduct = (this as BarProduct).Clone();
			BarBasketProduct clonedObject = new BarBasketProduct(barProduct);
			clonedObject.Quantity = this.Quantity;
			return clonedObject;
		}
	}
}
