using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Framework.Models;

namespace Api.Interfaces
{
	public interface IPMSService
	{
		Task<List<Reservation>> GetReservations(DateTime datetime);
	}
}
