namespace Framework.Models
{
	public class PaymentConfiguration
	{
		public bool UseBiometrics {get;set;}

		public PaymentConfiguration Clone()
		{
			return new PaymentConfiguration{ UseBiometrics = this.UseBiometrics };
		}
	}
}
