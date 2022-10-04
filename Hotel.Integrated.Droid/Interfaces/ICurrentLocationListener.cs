using Android.Locations;

namespace Hotel.Integrated.Droid.Interfaces
{
	public interface ICurrentLocationListener
	{
		void LocationUpdate(Location location);
	}
}