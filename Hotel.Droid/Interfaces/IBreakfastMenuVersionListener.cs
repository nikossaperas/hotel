using Framework.Models;

namespace Hotel.Droid.Interfaces
{
	public interface IBreakfastMenuVersionListener
	{
		void HandleBreakfastMenuVersion(string version);
		void HandleBreakfstMenuModel(BreakfastMenu menu, string message);
	}
}