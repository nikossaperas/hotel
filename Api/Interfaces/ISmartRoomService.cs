using System;
using System.Threading;
using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface ISmartRoomService
	{
		Task<bool> TurnACOff(string roomNumber);
	}
}

