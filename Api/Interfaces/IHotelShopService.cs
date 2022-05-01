using Framework.Models;
using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IHotelShopService
	{
	   public Task<HotelShopProducts> GetHotelShopProducts();
	   public Task Start();
	}
}
