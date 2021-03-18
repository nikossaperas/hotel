using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IBreakfastMenuService
	{
		Task Start();
		Task Update(Framework.Models.BreakfastMenu model);
		Framework.Models.BreakfastMenu GetBreakfastMenu();
		Task AddBreakfastMenuItem(Framework.Models.BreakfastMenuItemModel mealMenuItem);
	}
}
