namespace Hotel.Droid.Interfaces
{
	public interface IGooglePlayInstallReferrerService
	{
		public void VerifyReservationFromInstallReferrer();
		public void EndConnection();
		public string GetReferrerUrl();
	}
}