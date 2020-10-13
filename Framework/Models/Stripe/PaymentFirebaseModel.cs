namespace Framework.Models.Stripe
{
	public class PaymentFirebaseObject
	{
		public PaymentFirebaseWrapperObject PaymentInfo { get; set; }
	}

	public class PaymentFirebaseWrapperObject
	{
		public PaymentRequest PaymentRequest { get; set; }
	}

	public class StripePaymentFirebaseObject
	{
		public StripePaymentFirebaseWrapperObject PaymentInfo { get; set; }
	}

	public class StripePaymentFirebaseWrapperObject
	{
		public string TransactionRequest { get; set; }

		public string TransactionResponse { get; set; }

		public string WebHookContent { get; set; }
	}

}
	
