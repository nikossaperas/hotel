namespace Framework.Interfaces
{
	public interface IPaidRequestModel
	{
		string Total { get; set; }
		string Payment3DSecureRedirectUrl { get; set; }
		string PaymentMethod { get; set; }
	}
}
