using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IViewRenderService
	{
		Task<string> RenderToStringAsync(string viewName, object model);
	}
}
