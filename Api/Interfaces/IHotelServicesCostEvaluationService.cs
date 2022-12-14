using System;
using Framework.Models;

namespace Api.Interfaces
{
	public interface IHotelServicesCostEvaluationService
	{
        TransferRequestCostResponse EvaluateTransferRequestCost(double fromLat, double fromLng, double toLat, double toLng);
        string GetShowMapAreasUrl();
    }
}

