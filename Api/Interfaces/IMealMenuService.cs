using Framework.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IMealMenuService
	{
		Task Start();
		Task Update(MealMenu model);
		Task<MealMenu> GetMealMenu();
		Task AddMealMenuItem(MealMenuItemModel mealMenuItem);
		Task UpdateMealMenuCategories(IEnumerable<MealMenuCategoryModel> updatedMenuCategories);
	}
}
