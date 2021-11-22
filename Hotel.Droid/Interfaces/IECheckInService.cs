namespace Hotel.Droid.Interfaces
{
	public interface IECheckInService
	{
		bool IsECheckinServiceCompleted();
		void CompleteECheckIn();
	}
}