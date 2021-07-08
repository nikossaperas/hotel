using System;
using System.Collections.Generic;
using Framework.Models;

namespace Hotel.iOS.Interfaces
{
    public interface ISunbedRequestBasket
    {
		void AddSunbedRequest(SunbedRequest sunbedRequest);
		void RemoveSunbedRequest(SunbedRequest sunbedRequest);
		void ClearBasket();
		IObservable<SunbedRequest> Notifications { get; }
		List<SunbedRequest> GetSunbedRequests();
		bool SunbedsResrvationsLimitReached();
		int GetSunbedRequestsCount();
		void SetTomorrowSelected(bool todaySelected);
		bool GetTomorrowSelected();
	}
}
