namespace Hotel.Droid.Interfaces
{
	public interface IECheckInService
	{
		bool IsECheckinServiceCompleted();
		void CompleteECheckIn();
		void ResetECheckIn();

		bool IsECheckinServiceUploadCompleted();
		void CompleteECheckInUplaod();
		void ResetECheckInUplaod();

		void CheckECheckInSubmition();
	}
}