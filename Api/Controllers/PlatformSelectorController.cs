using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("{hotelName}/[controller]")]
    public class PlatformSelectorController : MultitenantControllerBase
    {
        [HttpGet]
        public IActionResult PlatformSelector()
        {
            return View();
        }
    }
}
