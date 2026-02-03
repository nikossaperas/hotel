using System.Linq;
using System.Threading.Tasks;
using Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("[controller]")]
    public class PlatformSelectorForRoomNumberController : Controller
    {
        IReservationService ReservationService { get; set; }
		
        public PlatformSelectorForRoomNumberController(IReservationService reservationService)
        {
            this.ReservationService = reservationService;
        }
		
        [HttpGet]
        public async Task<IActionResult> PlatformSelectorForRoomNumber(string roomNumber)
        {
            var reservation = (await this.ReservationService.GetAllReservationsForRoomNumber(roomNumber)).FirstOrDefault();
			
            if (reservation == null)
                return NotFound();
			
            return RedirectToAction(
                actionName:nameof(PlatformSelectorController.PlatformSelector),
                controllerName:  "PlatformSelector",
                new { uniqueId = reservation.ReservationCode });
        }
        
    }
}