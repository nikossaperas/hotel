using System;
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

		public WineMenu ToWineMenu()
		{
			WineMenu wineMenu = new WineMenu();

			wineMenu.MenuCategories = new List<WineMenuCategoryModel>();

			foreach (BarProductCategory barProductCategory in this.ProductCategories)
			{
				WineMenuCategoryModel newcategory = new WineMenuCategoryModel
				{
					Id = barProductCategory.Id,
					Name = barProductCategory.CategoryName,
					Order = barProductCategory.Index
				};

				newcategory.CategoryItems = new List<WineMenuItemModel>();

				foreach (var barProduct in barProductCategory.Products)
				{
					newcategory.CategoryItems.Add(new WineMenuItemModel
					{
						Id = barProduct.Id,
						Image = barProduct.Image,
						IsAvailable = barProduct.IsAvailable,
						Title = barProduct.Title,
						CategoryId = barProduct.CategoryId,
						Price = barProduct.Price,
						Category = (WineMenuCategory)Enum.Parse(typeof(WineMenuCategory), barProductCategory.CategoryName)
					});
				}

				wineMenu.MenuCategories.Add(newcategory);
			}

			return wineMenu;
		}

		public static BarProducts FromWineMenu(WineMenu wineMenu)
		{
			BarProducts barProducts = new BarProducts();
			barProducts.ProductCategories = new List<BarProductCategory>();

			foreach (WineMenuCategoryModel wineMenuCategory in wineMenu.MenuCategories)
			{
				BarProductCategory barProductCateogry = new BarProductCategory { Id = wineMenuCategory.Id, CategoryName = wineMenuCategory.Name, Index = wineMenuCategory.Order, Products = new List<BarProduct>() };

				foreach (WineMenuItemModel wineMenuItem in wineMenuCategory.CategoryItems)
				{
					BarProduct barProduct = new BarProduct
					{
						Id = wineMenuItem.Id,
						CategoryId = barProductCateogry.Id,
						IsAvailable = wineMenuItem.IsAvailable,
						Price = wineMenuItem.Price,
						Title = wineMenuItem.Title,
						Image = wineMenuItem.Image
					};

					barProductCateogry.Products.Add(barProduct);
				}

				barProducts.ProductCategories.Add(barProductCateogry);
			}

			return barProducts;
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
		public string PhotoEncodedString { get;set;}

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

		public static BarProduct FromWineMenuItem(WineMenuItemModel wineMenuItem)
		{
			return new BarProduct { Id = wineMenuItem.Id,
				                    CategoryId = wineMenuItem.CategoryId,
									IsAvailable = wineMenuItem.IsAvailable,	
									PhotoEncodedString = wineMenuItem.PhotoEncodedString,
									Price = wineMenuItem.Price,
									Image = wineMenuItem.Image,
									Title = wineMenuItem.Title };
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
		public BarBasketProduct()
		{

		}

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
