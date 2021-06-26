using Framework.Models;

namespace Hotel.Droid.Interfaces
{
	public interface ISunbedRequestBasket
	{
		void AddSunbedRequest(SunbedRequest sunbedRequest);
		void RemoveSunbedRequest(SunbedRequest sunbedRequest);
		void ClearBasket();
	}
}