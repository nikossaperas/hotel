using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Framework.Models
{
    public class MealMenu
    {
        public string Version { get; set; }

        public List<MealMenuCategoryModel> MenuCategories { get; set; }

        public List<MealMenuItemFlatModel> ToMealMenuItemFlatModels()
        {
            List<MealMenuItemFlatModel> flatModels = new List<MealMenuItemFlatModel>();
            int flatOrder = 0;
            
            foreach (MealMenuCategoryModel category in this.MenuCategories.OrderBy(c => c.Order))
            {
                flatModels.Add(new MealMenuItemFlatModel { Title = category.Name, IsCategory = true, CategoryOrder = category.Order, Id = category.Id, Order = flatOrder });
                flatOrder++;
                foreach (MealMenuItemModel mealMenuItemModel in category.CategoryItems.OrderBy(i => i.Order))
                {
                    MealMenuItemFlatModel mealMenuItemFlatModel = new MealMenuItemFlatModel();
                    mealMenuItemFlatModel.Category = mealMenuItemModel.Category;
                    mealMenuItemFlatModel.CategoryId = mealMenuItemModel.CategoryId;
                    mealMenuItemFlatModel.Id = mealMenuItemModel.Id;
                    mealMenuItemFlatModel.Image = mealMenuItemModel.Image;
                    mealMenuItemFlatModel.LongDescription = mealMenuItemModel.LongDescription;
                    mealMenuItemFlatModel.Price = mealMenuItemModel.Price;
                    mealMenuItemFlatModel.ShortDescription = mealMenuItemModel.ShortDescription;
                    mealMenuItemFlatModel.Title = mealMenuItemModel.Title;
                    mealMenuItemFlatModel.IsAvailable = mealMenuItemModel.IsAvailable;
                    mealMenuItemFlatModel.IsCategory = false;
                    mealMenuItemFlatModel.Order = flatOrder;                    
                    flatModels.Add(mealMenuItemFlatModel);
                    flatOrder++;
                }
            }
            return flatModels;
        }

        public static List<MealMenuCategoryModel> FromMealMenuFlatModel(List<MealMenuItemFlatModel> flatModel, List<MealMenuItemFlatModel> categories)
        {
            List<MealMenuCategoryModel> result = new List<MealMenuCategoryModel>();
            foreach (MealMenuItemFlatModel mealMenuCategoryItemFlatModel in categories)
            {
                MealMenuCategoryModel categoryModel = new MealMenuCategoryModel
                {
                    Id = mealMenuCategoryItemFlatModel.Id,
                    Name = mealMenuCategoryItemFlatModel.Title,
                    Order = mealMenuCategoryItemFlatModel.CategoryOrder,
                    CategoryItems = new List<MealMenuItemModel>()
                };

                List<MealMenuItemModel> categoryItems = new List<MealMenuItemModel>();
                IOrderedEnumerable<MealMenuItemFlatModel> categoryFlatItems = flatModel.Where(item => item.IsCategory == false && item.CategoryId == mealMenuCategoryItemFlatModel.Id).OrderBy(item => item.Order);
                foreach (MealMenuItemFlatModel mealMenuFlatItemModel in categoryFlatItems)
                {
                    categoryItems.Add(new MealMenuItemModel
                    {
                        Id = mealMenuFlatItemModel.Id,
                        IsAvailable = mealMenuFlatItemModel.IsAvailable,
                        Price = mealMenuFlatItemModel.Price,
                        Title = mealMenuFlatItemModel.Title,
                        CategoryId = mealMenuFlatItemModel.CategoryId,
                        ShortDescription = mealMenuFlatItemModel.ShortDescription,
                        LongDescription = mealMenuFlatItemModel.LongDescription,
                        Order = mealMenuFlatItemModel.Order,
                        Category = mealMenuFlatItemModel.Category,
                        Image = mealMenuFlatItemModel.Image
                    });
                }

                categoryModel.CategoryItems.AddRange(categoryItems);

                result.Add(categoryModel);
            }
            return result;
        }


        public List<MealMenuItemFlatModel> GetCategories()
        {
            List<MealMenuItemFlatModel> flatModels = new List<MealMenuItemFlatModel>();
            int flatOrder = 0;
            foreach (MealMenuCategoryModel category in this.MenuCategories.OrderBy(c => c.Order))
            {
                flatModels.Add(new MealMenuItemFlatModel { Title = category.Name, IsCategory = true, Id = category.Id, Order = flatOrder });
                flatOrder++;
            }
            return flatModels;
        }
    }

    public class MealMenuCategoryModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int Order { get; set; }
        public List<MealMenuItemModel> CategoryItems { get; set; }
    }

    public class MealMenuItemModel
    {
        public string Id { get; set; }

        public string Title { get; set; }

        public string ShortDescription { get; set; }

        public string LongDescription { get; set; }

        public string Image { get; set; }

        public string Price { get; set; }

        public string CategoryId { get; set; }

        public bool IsAvailable { get; set; }

        public MealMenuCategory Category { get; set; }

        public int Order { get; set; }
        [JsonIgnore]
        public string PhotoPath { get; set; }
        public string PhotoEncodedString { get; set; }
    }

    public enum MealMenuCategory
    {
        Starter,
        Salad,
        Main,
        Desert,
        Wine
    }

    public class MealMenuItemFlatModel : MealMenuItemModel
    {
        public int CategoryOrder { get; set; }
        public bool IsCategory { get; set; }

        public int Quantity { get; set; }

        public string Notes { get; set; }        

        public MealMenuItemFlatModel GetCopy()
        {
            MealMenuItemFlatModel modelCopy = new MealMenuItemFlatModel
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
