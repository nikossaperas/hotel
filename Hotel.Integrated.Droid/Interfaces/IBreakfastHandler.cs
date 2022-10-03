using Framework.Models;

namespace Hotel.Droid.Interfaces
{
	public interface IBreakfastHandler
	{
		void HandleBreakfastMenuVersion(string version);
		void HandleBreakfastMenuModel(BreakfastMenu menu, string message);
	}
}