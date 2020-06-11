using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api.Services.Events
{
	public interface IEventsService
	{
		Task NotifyForTodayEvents();
	}

	public class EventsService : IEventsService
	{
		public async Task NotifyForTodayEvents()
		{
			await Task.CompletedTask;

			var sssss = "Sds";
		}
	}
}
