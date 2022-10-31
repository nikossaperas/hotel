using System;

namespace Framework.Models
{
	public class Reservation : CreateReservationRequest
	{
		public string ReservationCode { get; set; }

		public string PMSReservationId { get; set; }

		public bool EMailSent { get;set;}
	}

	public class CreateReservationRequest
	{
		public DateTime CheckInDate { get; set; }

		public DateTime CheckOutDate { get; set; }

		public string EMail { get; set; }

		public string RoomNumber { get; set; }
	}

	public class CreateReservationResponse
	{
		public bool Success { get; set; }

		public string ErrorMessage { get; set; }

		public string ReservationCode { get; set; }
	}
}
