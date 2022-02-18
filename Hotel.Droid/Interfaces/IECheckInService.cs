using System.Threading.Tasks;

namespace Hotel.Droid.Interfaces
{
	public interface IECheckInService
	{
		bool IsECheckinServiceCompleted();
		void CompleteECheckIn();
		Task ResetECheckIn();

		bool IsECheckinServiceUploadCompleted();
		void CompleteECheckInUplaod();
		void ResetECheckInUplaod();

		void CheckECheckInSubmition();
	}
}