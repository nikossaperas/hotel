using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IWeatherService
	{
		Task NotifyForTodaysWeather();
	}
}
