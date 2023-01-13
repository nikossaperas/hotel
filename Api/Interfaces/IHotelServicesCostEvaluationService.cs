using Api.Configuration;
using System.Collections.Generic;
using Framework.Models;
using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IHotelServicesCostEvaluationService
	{
        TransferRequestCostResponse EvaluateTransferRequestCost(double fromLat, double fromLng, double toLat, double toLng);
        string GetShowMapAreasUrl();
        Task<List<MapSquareArea>> GetMapSquareAreasPolygons();
        Task SaveMapSquareAreasToDatabase(List<MapSquareArea> mapSquareAreas);
    }
}

