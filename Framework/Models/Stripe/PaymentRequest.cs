namespace Framework.Models.Stripe
{
	public class PaymentRequest
	{
		public string userfirebasetoken { get; set; }
		public string requestkey { get; set; }
		public string requesttype { get; set; }
		public string amount { get; set; }
		public string description { get; set; }
		public string installationId { get; set; }
		public string email { get; set; }
	}
}
