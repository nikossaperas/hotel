using Framework.Models;
using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IBarService
	{
		public BarProducts GetBarProducts();
		public Task Update(BarProducts barProducts);
		public Task AddBarMenuMenuItem(BarProduct newbarProduct);
		public Task Start();
	}
}
