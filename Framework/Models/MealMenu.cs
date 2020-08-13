using System.Collections.Generic;

namespace Framework.Models
{
    public class MealMenu
    {
        public string Version { get; set; }
        public List<MealMenuCategoryModel> MenuCategories { get; set; }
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
}
