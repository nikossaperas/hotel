using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Framework.Models
{
	public class BreakfastMenu
    {
        public string Version { get; set; }

        public List<BreakfastMenuCategoryModel> MenuCategories { get; set; }

        public List<BreakfastMenuItemFlatModel> ToBreakfastMenuItemFlatModels()
        {
            List<BreakfastMenuItemFlatModel> flatModels = new List<BreakfastMenuItemFlatModel>();
            int flatOrder = 0;
            foreach (BreakfastMenuCategoryModel category in this.MenuCategories.OrderBy(c => c.Order))
            {
                flatModels.Add(new BreakfastMenuItemFlatModel { Title = category.Name, IsCategory = true, CategoryOrder = category.Order, Id = category.Id, Order = flatOrder });
                flatOrder++;
                foreach (BreakfastMenuItemModel BreakfastMenuItemModel in category.CategoryItems.OrderBy(i => i.Order))
                {
                    BreakfastMenuItemFlatModel BreakfastMenuItemFlatModel = new BreakfastMenuItemFlatModel();
                    BreakfastMenuItemFlatModel.Category = BreakfastMenuItemModel.Category;
                    BreakfastMenuItemFlatModel.CategoryId = BreakfastMenuItemModel.CategoryId;
                    BreakfastMenuItemFlatModel.Id = BreakfastMenuItemModel.Id;
                    BreakfastMenuItemFlatModel.Image = BreakfastMenuItemModel.Image;
                    BreakfastMenuItemFlatModel.LongDescription = BreakfastMenuItemModel.LongDescription;
                    BreakfastMenuItemFlatModel.Price = BreakfastMenuItemModel.Price;
                    BreakfastMenuItemFlatModel.ShortDescription = BreakfastMenuItemModel.ShortDescription;
                    BreakfastMenuItemFlatModel.Title = BreakfastMenuItemModel.Title;
                    BreakfastMenuItemFlatModel.IsAvailable = BreakfastMenuItemModel.IsAvailable;
                    BreakfastMenuItemFlatModel.IsCategory = false;
                    BreakfastMenuItemFlatModel.Order = flatOrder;
                    flatModels.Add(BreakfastMenuItemFlatModel);
                    flatOrder++;
                }
            }
            return flatModels;
        }

        public static List<BreakfastMenuCategoryModel> FromBreakfastMenuFlatModel(List<BreakfastMenuItemFlatModel> flatModel, List<BreakfastMenuItemFlatModel> categories)
        {
            List<BreakfastMenuCategoryModel> result = new List<BreakfastMenuCategoryModel>();
            foreach (BreakfastMenuItemFlatModel BreakfastMenuCategoryItemFlatModel in categories)
            {
                BreakfastMenuCategoryModel categoryModel = new BreakfastMenuCategoryModel
                {
                    Id = BreakfastMenuCategoryItemFlatModel.Id,
                    Name = BreakfastMenuCategoryItemFlatModel.Title,
                    Order = BreakfastMenuCategoryItemFlatModel.CategoryOrder,
                    CategoryItems = new List<BreakfastMenuItemModel>()
                };

                List<BreakfastMenuItemModel> categoryItems = new List<BreakfastMenuItemModel>();
                IOrderedEnumerable<BreakfastMenuItemFlatModel> categoryFlatItems = flatModel.Where(item => item.IsCategory == false && item.CategoryId == BreakfastMenuCategoryItemFlatModel.Id).OrderBy(item => item.Order);
                foreach (BreakfastMenuItemFlatModel BreakfastMenuFlatItemModel in categoryFlatItems)
                {
                    categoryItems.Add(new BreakfastMenuItemModel
                    {
                        Id = BreakfastMenuFlatItemModel.Id,
                        IsAvailable = BreakfastMenuFlatItemModel.IsAvailable,
                        Price = BreakfastMenuFlatItemModel.Price,
                        Title = BreakfastMenuFlatItemModel.Title,
                        CategoryId = BreakfastMenuFlatItemModel.CategoryId,
                        ShortDescription = BreakfastMenuFlatItemModel.ShortDescription,
                        LongDescription = BreakfastMenuFlatItemModel.LongDescription,
                        Order = BreakfastMenuFlatItemModel.Order,
                        Category = BreakfastMenuFlatItemModel.Category,
                        Image = BreakfastMenuFlatItemModel.Image
                    });
                }

                categoryModel.CategoryItems.AddRange(categoryItems);

                result.Add(categoryModel);
            }
            return result;
        }


        public List<BreakfastMenuItemFlatModel> GetCategories()
        {
            List<BreakfastMenuItemFlatModel> flatModels = new List<BreakfastMenuItemFlatModel>();
            int flatOrder = 0;
            foreach (BreakfastMenuCategoryModel category in this.MenuCategories.OrderBy(c => c.Order))
            {
                flatModels.Add(new BreakfastMenuItemFlatModel { Title = category.Name, IsCategory = true, Id = category.Id, Order = flatOrder });
                flatOrder++;
            }
            return flatModels;
        }
    }

    public class BreakfastMenuCategoryModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int Order { get; set; }
        public List<BreakfastMenuItemModel> CategoryItems { get; set; }
    }

    public class BreakfastMenuItemModel
    {
        public string Id { get; set; }

        public string Title { get; set; }

        public string ShortDescription { get; set; }

        public string LongDescription { get; set; }

        public string Image { get; set; }

        public string Price { get; set; }

        public string CategoryId { get; set; }

        public bool IsAvailable { get; set; }

        public BreakfastMenuCategory Category { get; set; }

        public int Order { get; set; }
        [JsonIgnore]
        public string PhotoPath { get; set; }
        public string PhotoEncodedString { get; set; }
    }

    public enum BreakfastMenuCategory
    {
        Beverages,
        Pastries,
        Dairy,
        Fruits,
        Sweets,
        Savory,
        ColdCuts,
        Eggs,
        Spreads,
        Serials
    }

    public class BreakfastMenuItemFlatModel : BreakfastMenuItemModel
    {
        public int CategoryOrder { get; set; }
        public bool IsCategory { get; set; }

        public int Quantity { get; set; }

        public string Notes { get; set; }        

        public BreakfastMenuItemFlatModel GetCopy()
        {
            BreakfastMenuItemFlatModel modelCopy = new BreakfastMenuItemFlatModel
            {
                IsCategory = this.IsCategory,
                CategoryOrder = this.CategoryOrder,
                Category = this.Category,
                Id = this.Id,
                Image = this.Image,
                LongDescription = this.LongDescription,
                Order = this.Order,
                Price = this.Price,
                ShortDescription = this.ShortDescription,
                Title = this.Title,
                CategoryId = this.CategoryId,
                Quantity = this.Quantity,
                Notes = this.Notes,
                IsAvailable = this.IsAvailable
            };

            return modelCopy;
        }
    }
}
