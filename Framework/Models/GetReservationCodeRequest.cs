namespace Framework.Models
{
	public class GetReservationCodeRequest
	{		
		public string checkindate { get; set; }
		
		public string checkoutdate { get; set; }
				
		public string eaddress { get; set; }

		public string roomnumber { get; set; }
	}
}
