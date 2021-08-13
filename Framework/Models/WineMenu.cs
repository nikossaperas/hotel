using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Framework.Models
{
	public class WineMenu
	{
		public List<WineMenuCategoryModel> MenuCategories { get; set; }

		public List<WineMenuItemFlatModel> ToWineMenuItemFlatModels()
		{
			List<WineMenuItemFlatModel> flatModels = new List<WineMenuItemFlatModel>();
			int flatOrder = 0;
			foreach (WineMenuCategoryModel category in this.MenuCategories.OrderBy(c => c.Order))
			{
				flatModels.Add(new WineMenuItemFlatModel { Title = category.Name, IsCategory = true, CategoryOrder = category.Order, Id = category.Id, Order = flatOrder });
				flatOrder++;
				foreach (WineMenuItemModel WineMenuItemModel in category.CategoryItems.OrderBy(i => i.Order))
				{
					WineMenuItemFlatModel WineMenuItemFlatModel = new WineMenuItemFlatModel();
					WineMenuItemFlatModel.Category = WineMenuItemModel.Category;
					WineMenuItemFlatModel.CategoryId = WineMenuItemModel.CategoryId;					
					WineMenuItemFlatModel.Id = WineMenuItemModel.Id;
					WineMenuItemFlatModel.Image = WineMenuItemModel.Image;
					WineMenuItemFlatModel.ShortDescription = WineMenuItemModel.ShortDescription;
					WineMenuItemFlatModel.Title = WineMenuItemModel.Title;
					WineMenuItemFlatModel.IsAvailable = WineMenuItemModel.IsAvailable;
					WineMenuItemFlatModel.IsCategory = false;
					WineMenuItemFlatModel.Price = WineMenuItemModel.Price;
					WineMenuItemFlatModel.Order = flatOrder;					
					flatModels.Add(WineMenuItemFlatModel);
					flatOrder++;
				}
			}
			return flatModels;
		}

		public static List<WineMenuCategoryModel> FromWineMenuFlatModel(List<WineMenuItemFlatModel> flatModel, List<WineMenuItemFlatModel> categories)
		{
			List<WineMenuCategoryModel> result = new List<WineMenuCategoryModel>();
			foreach (WineMenuItemFlatModel WineMenuCategoryItemFlatModel in categories)
			{
				WineMenuCategoryModel categoryModel = new WineMenuCategoryModel
				{
					Id = WineMenuCategoryItemFlatModel.Id,
					Name = WineMenuCategoryItemFlatModel.Title,
					Order = WineMenuCategoryItemFlatModel.CategoryOrder,
					CategoryItems = new List<WineMenuItemModel>()
				};

				List<WineMenuItemModel> categoryItems = new List<WineMenuItemModel>();
				IOrderedEnumerable<WineMenuItemFlatModel> categoryFlatItems = flatModel.Where(item => item.IsCategory == false && item.CategoryId == WineMenuCategoryItemFlatModel.Id).OrderBy(item => item.Order);
				foreach (WineMenuItemFlatModel WineMenuFlatItemModel in categoryFlatItems)
				{
					categoryItems.Add(new WineMenuItemModel
					{
						Id = WineMenuFlatItemModel.Id,
						IsAvailable = WineMenuFlatItemModel.IsAvailable,
						Title = WineMenuFlatItemModel.Title,
						CategoryId = WineMenuFlatItemModel.CategoryId,
						ShortDescription = WineMenuFlatItemModel.ShortDescription,
						Order = WineMenuFlatItemModel.Order,
						Category = WineMenuFlatItemModel.Category,
						Image = WineMenuFlatItemModel.Image,
						Price = WineMenuFlatItemModel.Price					
					});
				}

				categoryModel.CategoryItems.AddRange(categoryItems);

				result.Add(categoryModel);
			}
			return result;
		}

		public List<WineMenuItemFlatModel> GetCategories()
		{
			List<WineMenuItemFlatModel> flatModels = new List<WineMenuItemFlatModel>();
			int flatOrder = 0;
			foreach (WineMenuCategoryModel category in this.MenuCategories.OrderBy(c => c.Order))
			{
				flatModels.Add(new WineMenuItemFlatModel { Title = category.Name, IsCategory = true, Id = category.Id, Order = flatOrder });
				flatOrder++;
			}
			return flatModels;
		}
	}

	public class WineMenuCategoryModel
	{
		public string Id { get; set; }
		public string Name { get; set; }
		public int Order { get; set; }		
		public List<WineMenuItemModel> CategoryItems { get; set; }
	}

	public class WineMenuItemModel
	{
		public string Id { get; set; }

		public string Title { get; set; }

		public string ShortDescription { get; set; }

		public string Image { get; set; }

		public string CategoryId { get; set; }

		public bool IsAvailable { get; set; }

		public WineMenuCategory Category { get; set; }
		public string Price{get;set;}

		public int Order { get; set; }
		[JsonIgnore]
		public string PhotoPath { get; set; }
		public string PhotoEncodedString { get; set; }
	}

	public enum WineMenuCategory
	{
		Whites,
		Reds,
		Champagnes,
		Cocktails		
	}

	public class WineMenuItemFlatModel : WineMenuItemModel
	{
		public int CategoryOrder { get; set; }
		public bool IsCategory { get; set; }

		public int Quantity { get; set; }	

		public WineMenuItemFlatModel GetCopy()
		{
			WineMenuItemFlatModel modelCopy = new WineMenuItemFlatModel
			{
				IsCategory = this.IsCategory,
				CategoryOrder = this.CategoryOrder,
				Category = this.Category,
				Id = this.Id,
				Image = this.Image,
				Order = this.Order,
				ShortDescription = this.ShortDescription,
				Title = this.Title,
				CategoryId = this.CategoryId,
				Quantity = this.Quantity,
				Price = this.Price,
				IsAvailable = this.IsAvailable,					
			};

			return modelCopy;
		}
	}
}
