using Framework.Models;

namespace Hotel.Droid.Interfaces
{
	public interface IBreakfastActivity
	{
		void HandleBreakfastMenuVersion(string version);
		void HandleBreakfstMenuModel(BreakfastMenu menu, string message);
	}
}