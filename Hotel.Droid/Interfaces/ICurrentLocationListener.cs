using Android.Locations;

namespace Hotel.Droid.Interfaces
{
	public interface ICurrentLocationListener
	{
		void LocationUpdate(Location location);
	}
}