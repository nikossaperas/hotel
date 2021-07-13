using Framework.Models;
using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IHotelShopService
	{
	   public HotelShopProducts	GetHotelShopProducts();
	   public Task Start();
	}
}
