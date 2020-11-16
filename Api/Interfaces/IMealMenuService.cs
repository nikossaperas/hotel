using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IMealMenuService
	{
		Task Start();
		Task Update(Framework.Models.MealMenu model);
		Framework.Models.MealMenu GetMealMenu();
		Task AddMealMenuItem(Framework.Models.MealMenuItemModel mealMenuItem);
	}
}
