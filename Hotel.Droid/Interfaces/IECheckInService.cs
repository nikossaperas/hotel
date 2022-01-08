namespace Hotel.Droid.Interfaces
{
	public interface IECheckInService
	{
		bool IsECheckinServiceCompleted();
		bool IsECheckinServiceUploadCompleted();
		void CompleteECheckIn();
		void CompleteECheckInUplaod();
		void ResetECheckInUplaod();
		void CheckECheckInSubmition();
	}
}