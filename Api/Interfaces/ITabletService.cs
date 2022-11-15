using System;
using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface ITabletService
	{
		Task<byte[]> GetTabletImage(string roomCode);
    }
}

