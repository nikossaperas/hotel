using Framework.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IBreakfastService
	{
		Task Start();
		Task Update(BreakfastMenu model);
		Task<BreakfastMenu> GetBreakfastMenu();
		Task AddBreakfastMenuItem(BreakfastMenuItemModel mealMenuItem);
		Task AddBreakfastCategoryPhoto(BreakfastMenuCategoryModel categoryModel);
		Task<SubmitBreakfastRequestResult> SubmitBreakfastRequest(BreakfastRequest breakfastRequest);
		Task UpdateBreakfastMenuCategories(IEnumerable<BreakfastMenuCategoryModel> updatedMenuCategories);
	}
}
