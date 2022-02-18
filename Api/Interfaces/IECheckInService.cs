using Framework.Models;
using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IECheckInService
	{
		void StoreECheckInData(ECheckInModel eCheckInModel);
		Task<byte[]> GetECheckInFiles(string reservationCode);
		Task<bool> CheckInFilesExist(string reservationCode);
		Task DeleteECheckInData(string reservationCode);
	}
}
