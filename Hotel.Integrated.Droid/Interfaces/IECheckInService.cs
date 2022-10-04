using System.Threading.Tasks;

namespace Hotel.Integrated.Droid.Interfaces
{
	public interface IECheckInService
	{
		Task<bool> IsECheckinServiceCompleted();
		Task CompleteECheckIn();
		Task ResetECheckIn();

		bool IsECheckinServiceUploadCompleted();
		void CompleteECheckInUplaod();
		Task ResetECheckInUplaod();

		Task<bool> CheckECheckInSubmition();
	}
}