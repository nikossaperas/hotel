namespace IlianthosHouses.Models
{
	public class VerifyReservationMail
	{
		public string InstallationId { get; set; }
		public string ReservationCode { get; set; }
		public string CoordinatesString { get; set; }
		public string AddressString { get; set; }
	}
}