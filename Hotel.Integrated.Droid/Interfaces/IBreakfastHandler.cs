using Framework.Models;

namespace Hotel.Integrated.Droid.Interfaces
{
	public interface IBreakfastHandler
	{
		void HandleBreakfastMenuVersion(string version);
		void HandleBreakfastMenuModel(BreakfastMenu menu, string message);
	}
}