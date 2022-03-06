using System;

namespace Framework.Models
{
	public class Complaint
	{
		public string Id { get; set; }

		public string ReservationCode { get; set; }

		public string RoomNumber { get; set; }

		public string Message { get; set; }

		public DateTime Created { get; set; }

		public string InstallationId { get; set; }

		public string Reply { get; set; }

		public DateTime Replied { get; set; }

		public string Status { get; set; }
	}
}
