namespace Hotel.Integrated.Droid.Interfaces
{
	public interface IGooglePlayInstallReferrerService
	{
		public void VerifyReservationFromInstallReferrer();
		public void EndConnection();
		public string GetReferrerUrl();
	}
}