using System;

namespace Framework.Models
{
	public class ReservationRequest
	{		
		public string ReservationCode { get; set; }

		public DateTime CheckInDate { get; set; }
		
		public DateTime CheckOutDate { get; set; }
				
		public string EMail { get; set; }

		public int RoomNumber { get; set; }

		public string InstallationId { get; set; }
	}
}
