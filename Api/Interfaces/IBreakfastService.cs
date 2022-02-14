using Framework.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IBreakfastService
	{
		Task Start();
		Task Update(Framework.Models.BreakfastMenu model);
		Framework.Models.BreakfastMenu GetBreakfastMenu();
		Task AddBreakfastMenuItem(Framework.Models.BreakfastMenuItemModel mealMenuItem);
		Task<SubmitBreakfastRequestResult> SubmitBreakfastRequest(BreakfastRequest breakfastRequest);
		Task UpdateBreakfastMenuCategories(IEnumerable<BreakfastMenuCategoryModel> updatedMenuCategories);
	}
}
