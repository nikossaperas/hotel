using System.Threading.Tasks;

namespace Hotel.Droid.Interfaces
{
	public interface IECheckInService
	{
		Task<bool> IsECheckinServiceCompleted();
		void CompleteECheckIn();
		Task ResetECheckIn();

		bool IsECheckinServiceUploadCompleted();
		void CompleteECheckInUplaod();
		Task ResetECheckInUplaod();

		Task CheckECheckInSubmition();
	}
}