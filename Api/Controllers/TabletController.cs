using System;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Api.Interfaces;
using System.Linq;
using Framework.Models;

namespace Api.Controllers
{
    [Route("[controller]")]
    public class TabletController : ControllerBase
    {
        IReservationService ReservationService { get; set; }

        public TabletController(IReservationService reservationService)
        {
            this.ReservationService = reservationService;
        }

        //TODO: GET QRCode for current reservation for room number
        // Get current reservation for room number - get the QR code alredy produced and add the literals..
        // https://www.adamrussell.com/adding-image-watermark-text-in-c-with-imagesh
        [HttpGet]
        [Route("GetImage/{roomCode}.png")]
        public async Task<IActionResult> GetTabletImage(string roomCode)
        {
            //Room Code will be consisted of 3 parts. The first two must be even and will be dived by 2 before evaluated in the Sum.
            //The 3rd part can be even or odd and will not be divided.

            string[] parts = roomCode.Split('-'); //246-24-7 

            //firstPart = parts[0]; //ex 246/2 = 123
            //secondPart = parts[1]; //ex 24/2 = 12 
            //thirdPart = parts[2]; //ex 7
            //Evaluation: 123 + 12 + 7 => Room Number 142

            int roomNumber = default;
            for(int i = 0; i < 3; i++)
            {
                if (i == 0 || i == 1)
                    roomNumber += (int.Parse(parts[i]))/2;
                else
                    roomNumber += int.Parse(parts[i]);   
            }

            Reservation currentReservation = (await this.ReservationService.GetCurrentReservationsForRoomNumber(roomNumber.ToString())).FirstOrDefault();

            byte[] image = this.ReservationService.GetQRCodeForReservationInfoAsImage(currentReservation?.ReservationCode);

            return File(image,"image/png",$"{roomCode}.png");
        }
    }
}

