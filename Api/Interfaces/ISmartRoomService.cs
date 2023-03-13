using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface ISmartRoomService
	{
		Task<bool> TurnACOff(string roomNumber);
		Task<bool> TurnACOn(string roomNumber, string temprature, string wind);
		Task VerifyLoginSessions();
    }
}

