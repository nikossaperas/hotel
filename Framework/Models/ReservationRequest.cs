namespace Framework.Models
{
	public class ReservationRequest
	{
		public ReservationRequest()
		{

		}

		public string Arrival { get; set; }	
		public string Departure { get; set; }		
		public string Email { get; set; }	
		public string Adults { get; set; }
		public string Kids { get; set; }
		public string Hellios { get; set; }
		public string Anthos { get; set; }
		public string Faethon { get; set; }
		public string FullName { get; set; }
		public string Address1 { get; set; }
		public string Address2 { get; set; }
		public string City { get; set; }
		public string Zip { get; set; }
	}
}
